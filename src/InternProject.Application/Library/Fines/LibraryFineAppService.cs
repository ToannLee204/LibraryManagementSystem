using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library;
using InternProject.Library.Fine.Dto;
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

        public LibraryFineAppService(
            IRepository<LibraryFine, int> fineRepository,
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<BorrowTicket, int> borrowTicketRepository,
            IRepository<Book, int> bookRepository,
            IRepository<Reader, int> readerRepository)
        {
            _fineRepository = fineRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _borrowTicketRepository = borrowTicketRepository;
            _bookRepository = bookRepository;
            _readerRepository = readerRepository;
        }

        public async Task<List<FineDto>> GetListAsync(FineInput input)
        {
            // LINQ Join lấy dữ liệu siêu tốc, map luôn CreationTime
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

            if (!string.IsNullOrEmpty(input.Status))
            {
                query = query.Where(x => x.Status == input.Status);
            }

            if (!string.IsNullOrEmpty(input.Search))
            {
                query = query.Where(x => x.ReaderName.Contains(input.Search) || x.BookTitle.Contains(input.Search));
            }

            var result = query.OrderByDescending(x => x.CreationTime).ToList();
            return await Task.FromResult(result);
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

        [AbpAuthorize]
        public async Task MarkAsPaidAsync(EntityDto<int> input)
        {
            var fine = await _fineRepository.GetAsync(input.Id);

            if (fine.Status == "Paid")
                throw new UserFriendlyException("Khoản phạt này đã được thanh toán!");

            fine.Status = "Paid";
            fine.PaidDate = DateTime.Now;

            await _fineRepository.UpdateAsync(fine);
        }

        [AbpAuthorize]
        public async Task DeleteAsync(EntityDto<int> input)
        {
            await _fineRepository.DeleteAsync(input.Id);
        }
    }
}