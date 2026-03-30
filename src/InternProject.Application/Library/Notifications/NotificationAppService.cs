using Abp.Application.Services;
using Abp.Domain.Repositories;
using InternProject.Library.Notifications.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InternProject.Library.Notifications
{
    public class NotificationAppService : ApplicationService, INotificationAppService
    {
        private readonly IRepository<Notification, int> _notificationRepo;
        private readonly IRepository<Reader, int> _readerRepo;
        private readonly IRepository<BorrowTicket, int> _ticketRepo;

        public NotificationAppService(
            IRepository<Notification, int> notificationRepo,
            IRepository<Reader, int> readerRepo,
            IRepository<BorrowTicket, int> ticketRepo)
        {
            _notificationRepo = notificationRepo;
            _readerRepo = readerRepo;
            _ticketRepo = ticketRepo;
        }

        public async Task<List<NotificationDto>> GetMyNotificationsAsync()
        {
            var userId = AbpSession.UserId;
            if (!userId.HasValue) return new List<NotificationDto>();

            var reader = await _readerRepo.FirstOrDefaultAsync(r => r.UserId == userId.Value);
            if (reader == null) return new List<NotificationDto>();

            return await _notificationRepo.GetAll()
                .Where(n => n.ReaderId == reader.Id)
                .OrderByDescending(n => n.CreatedDate)
                .Select(n => new NotificationDto
                {
                       Id = n.Id,
                       ReaderId = n.ReaderId,
                       Type = n.Type,
                       Title = n.Title,
                       Content = n.Content,
                       IsRead = n.IsRead,
                       CreatedDate = n.CreatedDate
                }).ToListAsync();
        }

        public async Task MarkAsReadAsync(int id)
        {
            var notification = await _notificationRepo.GetAsync(id);
            notification.IsRead = true;
            await _notificationRepo.UpdateAsync(notification);
        }

        public async Task CheckAndGenerateSystemNotificationsAsync()
        {
            var userId = AbpSession.UserId;
            if (!userId.HasValue) return;

            var reader = await _readerRepo.FirstOrDefaultAsync(r => r.UserId == userId.Value);
            if (reader == null) return;

            var today = DateTime.Now.Date;

            // Nhắc vụ Thẻ độc giả (Sắp hết / Đã hết)
            var daysToExpiry = (reader.CardExpiryDate.Date - today).TotalDays;
            if (daysToExpiry <= 7 && daysToExpiry >= 0)
            {
                await CreateIfNotSpammed(reader.Id, "Warning", "Sắp hết hạn thẻ", $"Thẻ của bạn sẽ hết hạn trong {daysToExpiry} ngày nữa.");
            }
            else if (daysToExpiry < 0)
            {
                await CreateIfNotSpammed(reader.Id, "Danger", "Thẻ đã hết hạn!", "Thẻ thư viện của bạn đã hết hạn, vui lòng gia hạn.");
            }

            // Nhắc vụ Trả sách (Sắp đến hạn / Quá hạn)
            var borrowingTickets = await _ticketRepo.GetAllListAsync(t => t.ReaderId == reader.Id && t.Status == "Borrowing");
            foreach (var t in borrowingTickets)
            {
                var daysToReturn = (t.DueDate.Date - today).TotalDays;
                if (daysToReturn <= 2 && daysToReturn >= 0)
                {
                    await CreateIfNotSpammed(reader.Id, "Warning", "Sắp đến hạn trả sách", $"Phiếu mượn #{t.Id} phải trả trong {daysToReturn} ngày nữa.");
                }
                else if (daysToReturn < 0)
                {
                    await CreateIfNotSpammed(reader.Id, "Danger", "Quá hạn trả sách!", $"Phiếu mượn #{t.Id} đã QUÁ HẠN {Math.Abs(daysToReturn)} ngày! Vui lòng trả sách ngay.");
                }
            }
        }

        public async Task MarkAllAsRead()
        {
            var userId = AbpSession.UserId; 

            var notifications = await _notificationRepo.GetAllListAsync(n => !n.IsRead);

            foreach (var noti in notifications)
            {
                noti.IsRead = true;
            }

        }
        private async Task CreateIfNotSpammed(int readerId, string type, string title, string content)
        {
            var today = DateTime.Now.Date;
            var isSpammed = await _notificationRepo.FirstOrDefaultAsync(n =>
                n.ReaderId == readerId &&
                n.Title == title &&
                n.CreatedDate >= today); 

            if (isSpammed == null)
            {
                await _notificationRepo.InsertAsync(new Notification
                {
                    ReaderId = readerId,
                    Type = type,
                    Title = title,
                    Content = content,
                    IsRead = false,
                    CreatedDate = DateTime.Now
                });
            }
        }
    }
}