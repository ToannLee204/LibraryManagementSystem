using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library;
using InternProject.Library.Fine.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InternProject.Library.Fine
{
    public class LibraryFineAppService : ApplicationService, ILibraryFineAppService
    {
        private readonly IRepository<LibraryFine, int> _fineRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IRepository<Notification, int> _notificationRepository;

        public LibraryFineAppService(
            IRepository<LibraryFine, int> fineRepository,
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<BorrowTicket, int> borrowTicketRepository,
            IRepository<Book, int> bookRepository,
            IRepository<Reader, int> readerRepository,
            IRepository<Notification, int> notificationRepository)
        {
            _fineRepository = fineRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _borrowTicketRepository = borrowTicketRepository;
            _bookRepository = bookRepository;
            _readerRepository = readerRepository;
            _notificationRepository = notificationRepository;
        }

        public async Task<PagedResultDto<FineDto>> GetListAsync(FineInput input)
        {
            var query = from fine in _fineRepository.GetAll()
                        join detail in _borrowTicketDetailRepository.GetAll() on fine.BorrowTicketDetailId equals detail.Id
                        join ticket in _borrowTicketRepository.GetAll() on detail.BorrowTicketId equals ticket.Id
                        join book in _bookRepository.GetAll() on detail.BookId equals book.Id
                        join reader in _readerRepository.GetAll() on ticket.ReaderId equals reader.Id
                        select new FineDto
                        {
                            Id = fine.Id,
                            BorrowTicketDetailId = fine.BorrowTicketDetailId,
                            BookTitle = book.Title,
                            ReaderName = reader.FullName,
                            CardNumber = reader.CardNumber,
                            Amount = fine.Amount,
                            Reason = fine.Reason,
                            Status = fine.Status,
                            PaidDate = fine.PaidDate,
                            Note = fine.Note,
                            CreationTime = fine.CreationTime
                        };

            // 1. Lọc theo trạng thái
            if (!string.IsNullOrEmpty(input.Status))
            {
                query = query.Where(x => x.Status == input.Status);
            }

            // 2. Lọc theo Lý do phạt
            if (!string.IsNullOrEmpty(input.Reason))
            {
                query = query.Where(x => x.Reason == input.Reason);
            }

            // 3. Lọc theo Số thẻ (Gõ chính xác ô Input Số thẻ)
            if (!string.IsNullOrEmpty(input.CardNumber))
            {
                var keyword = input.CardNumber.ToLower().Trim();
                query = query.Where(x => x.CardNumber != null && x.CardNumber.ToLower().Contains(keyword));
            }

            // 4. Lọc kết hợp ô Tìm kiếm chung (Bổ sung thêm tìm cả theo Số Thẻ)
            if (!string.IsNullOrEmpty(input.Search))
            {
                var searchKey = input.Search.ToLower().Trim();
                query = query.Where(x =>
                    x.ReaderName.ToLower().Contains(searchKey) ||
                    x.BookTitle.ToLower().Contains(searchKey) ||
                    (x.CardNumber != null && x.CardNumber.ToLower().Contains(searchKey))
                );
            }

            var totalCount = await query.CountAsync();

            var maxResult = input.MaxResultCount > 0 ? input.MaxResultCount : 10;
            var result = await query.OrderByDescending(x => x.CreationTime)
                                    .Skip(input.SkipCount)
                                    .Take(maxResult)
                                    .ToListAsync();

            // Trả về format PagedResult
            return new PagedResultDto<FineDto>(totalCount, result);
        }

        public async Task<FineDto> GetAsync(EntityDto<int> input)
        {
            var query = from fine in _fineRepository.GetAll()
                        where fine.Id == input.Id
                        join detail in _borrowTicketDetailRepository.GetAll() on fine.BorrowTicketDetailId equals detail.Id
                        join ticket in _borrowTicketRepository.GetAll() on detail.BorrowTicketId equals ticket.Id
                        join book in _bookRepository.GetAll() on detail.BookId equals book.Id
                        join reader in _readerRepository.GetAll() on ticket.ReaderId equals reader.Id
                        select new FineDto
                        {
                            Id = fine.Id,
                            BorrowTicketDetailId = fine.BorrowTicketDetailId,
                            BookTitle = book.Title,
                            ReaderName = reader.FullName,
                            CardNumber = reader.CardNumber,
                            Amount = fine.Amount,
                            Reason = fine.Reason,
                            Status = fine.Status,
                            PaidDate = fine.PaidDate,
                            Note = fine.Note,
                            CreationTime = fine.CreationTime
                        };

            return await Task.FromResult(query.FirstOrDefault());
        }

        [AbpAuthorize("Pages.Fines.Pay")]
        public async Task MarkAsPaidAsync(EntityDto<int> input)
        {
            var fine = await _fineRepository.GetAsync(input.Id);

            if (fine.Status == "Paid")
                throw new UserFriendlyException("Khoản phạt này đã được thanh toán!");

            fine.Status = "Paid";
            fine.PaidDate = DateTime.Now;

            await _fineRepository.UpdateAsync(fine);
        }

        [AbpAuthorize("Pages.Fines.Delete")]
        public async Task DeleteAsync(EntityDto<int> input)
        {
            await _fineRepository.DeleteAsync(input.Id);
        }

        [AbpAuthorize]
        public async Task<List<FineDto>> GetMyFinesAsync()
        {
            var currentUserId = AbpSession.UserId.Value;

            var query = from fine in _fineRepository.GetAll()
                        join detail in _borrowTicketDetailRepository.GetAll() on fine.BorrowTicketDetailId equals detail.Id
                        join ticket in _borrowTicketRepository.GetAll() on detail.BorrowTicketId equals ticket.Id
                        join book in _bookRepository.GetAll() on detail.BookId equals book.Id
                        join reader in _readerRepository.GetAll() on ticket.ReaderId equals reader.Id
                        where reader.UserId == currentUserId 
                        orderby fine.CreationTime descending
                        select new FineDto
                        {
                            Id = fine.Id,
                            BorrowTicketDetailId = fine.BorrowTicketDetailId,
                            BookTitle = book.Title,
                            Amount = fine.Amount,
                            Reason = fine.Reason,
                            Status = fine.Status,
                            PaidDate = fine.PaidDate,
                            CreationTime = fine.CreationTime
                        };

            return await query.ToListAsync();
        }

        [AbpAuthorize]
        public async Task ProcessPaymentSuccessAsync(long currentUserId)
        {
            var unpaidFines = await (from fine in _fineRepository.GetAll()
                                     join detail in _borrowTicketDetailRepository.GetAll() on fine.BorrowTicketDetailId equals detail.Id
                                     join ticket in _borrowTicketRepository.GetAll() on detail.BorrowTicketId equals ticket.Id
                                     join reader in _readerRepository.GetAll() on ticket.ReaderId equals reader.Id
                                     where reader.UserId == currentUserId && fine.Status == "Unpaid"
                                     select fine).ToListAsync();


            // Cập nhật toàn bộ thành Đã trả
            foreach (var fine in unpaidFines)
            {
                fine.Status = "Paid";
                fine.PaidDate = DateTime.Now;
                await _fineRepository.UpdateAsync(fine);
            }

            //await _notificationRepository.InsertAsync(new Notification
            //{
            //    ReaderId = targetReaderId,
            //    Type = "Success", // Màu xanh lá báo thành công
            //    Title = "Thanh toán thành công",
            //    Content = $"Bạn đã thanh toán hoàn tất số tiền phạt {totalPaid:N0} VNĐ qua Ví MoMo. Cảm ơn bạn!",
            //    IsRead = false,
            //    CreatedDate = DateTime.Now
            //});
        }
    }
}