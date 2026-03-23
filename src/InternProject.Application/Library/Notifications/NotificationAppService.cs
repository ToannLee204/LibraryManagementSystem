using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using InternProject.Library.Notifications.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InternProject.Library.Notifications
{
    public class NotificationAppService : ApplicationService, INotificationAppService
    {
        private readonly IRepository<Notification, int> _notificationRepository;
        private readonly IRepository<Reader, int> _readerRepository;

        public NotificationAppService(
            IRepository<Notification, int> notificationRepository,
            IRepository<Reader, int> readerRepository)
        {
            _notificationRepository = notificationRepository;
            _readerRepository = readerRepository;
        }

        public async Task<List<NotificationDto>> GetListAsync(NotificationInput input)
        {
            var notifications = await _notificationRepository.GetAllListAsync();
            var readers = await _readerRepository.GetAllListAsync();

            if (input.ReaderId.HasValue)
                notifications = notifications
                    .Where(n => n.ReaderId == input.ReaderId.Value)
                    .ToList();

            if (input.IsRead.HasValue)
                notifications = notifications
                    .Where(n => n.IsRead == input.IsRead.Value)
                    .ToList();

            if (!string.IsNullOrEmpty(input.Type))
                notifications = notifications
                    .Where(n => n.Type == input.Type)
                    .ToList();

            return notifications
                .OrderByDescending(n => n.CreatedDate)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    ReaderId = n.ReaderId,
                    ReaderName = readers.FirstOrDefault(r => r.Id == n.ReaderId)?.FullName,
                    Type = n.Type,
                    Title = n.Title,
                    Content = n.Content,
                    IsRead = n.IsRead,
                    CreatedDate = n.CreatedDate
                }).ToList();
        }

        [AbpAuthorize]
        public async Task CreateAsync(NotificationCreateInput input)
        {
            await _notificationRepository.InsertAsync(new Notification
            {
                ReaderId = input.ReaderId,
                Type = input.Type,
                Title = input.Title,
                Content = input.Content,
                IsRead = false,
                CreatedDate = DateTime.Now
            });
        }

        public async Task MarkAsReadAsync(int id)
        {
            var notification = await _notificationRepository.GetAsync(id);
            notification.IsRead = true;
            await _notificationRepository.UpdateAsync(notification);
        }

        public async Task MarkAllAsReadAsync(int readerId)
        {
            var notifications = await _notificationRepository
                .GetAllListAsync(n => n.ReaderId == readerId && !n.IsRead);
            foreach (var n in notifications)
            {
                n.IsRead = true;
                await _notificationRepository.UpdateAsync(n);
            }
        }

        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            await _notificationRepository.DeleteAsync(id);
        }
    }
}