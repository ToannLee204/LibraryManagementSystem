using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library;
using InternProject.Library.Fine;
using InternProject.Library.Fine.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

    public async Task<FineDto> GetAsync(EntityDto<int> input)
    {
        var fine = await _fineRepository.GetAsync(input.Id);
        var details = await _borrowTicketDetailRepository.GetAllListAsync();
        var tickets = await _borrowTicketRepository.GetAllListAsync();
        var books = await _bookRepository.GetAllListAsync();
        var readers = await _readerRepository.GetAllListAsync();

        return MapToDto(fine, details, tickets, books, readers);
    }

    public async Task<List<FineDto>> GetListAsync(FineInput input)
    {
        var fines = await _fineRepository.GetAllListAsync();

        if (!string.IsNullOrEmpty(input.Status))
            fines = fines.Where(f => f.Status == input.Status).ToList();

        var details = await _borrowTicketDetailRepository.GetAllListAsync();
        var tickets = await _borrowTicketRepository.GetAllListAsync();
        var books = await _bookRepository.GetAllListAsync();
        var readers = await _readerRepository.GetAllListAsync();

        var result = fines.Select(f => MapToDto(f, details, tickets, books, readers)).ToList();

        if (!string.IsNullOrEmpty(input.Search))
        {
            var search = input.Search.ToLower();
            result = result
                .Where(f => (f.ReaderName ?? "").ToLower().Contains(search)
                         || (f.BookTitle ?? "").ToLower().Contains(search))
                .ToList();
        }

        return result;
    }

    [AbpAuthorize]
    public async Task PayAsync(FinePayInput input)
    {
        var fine = await _fineRepository.GetAsync(input.Id);

        if (fine.Status == "Paid")
            throw new UserFriendlyException("Khoản phạt này đã được thanh toán!");

        fine.Status = "Paid";
        fine.PaidDate = DateTime.Now;
        if (!string.IsNullOrEmpty(input.Note))
            fine.Note = input.Note;

        await _fineRepository.UpdateAsync(fine);
    }

    [AbpAuthorize]
    public async Task DeleteAsync(int id)
    {
        await _fineRepository.DeleteAsync(id);
    }

    private FineDto MapToDto(
        LibraryFine fine,
        List<BorrowTicketDetail> details,
        List<BorrowTicket> tickets,
        List<Book> books,
        List<Reader> readers)
    {
        var detail = details.FirstOrDefault(d => d.Id == fine.BorrowTicketDetailId);
        var ticket = detail != null ? tickets.FirstOrDefault(t => t.Id == detail.BorrowTicketId) : null;
        var book = detail != null ? books.FirstOrDefault(b => b.Id == detail.BookId) : null;
        var reader = ticket != null ? readers.FirstOrDefault(r => r.Id == ticket.ReaderId) : null;

        return new FineDto
        {
            Id = fine.Id,
            BorrowTicketDetailId = fine.BorrowTicketDetailId,
            BookTitle = book?.Title,
            ReaderName = reader?.FullName,
            CardNumber = reader?.CardNumber,
            Amount = fine.Amount,
            Reason = fine.Reason,
            Status = fine.Status,
            PaidDate = fine.PaidDate,
            Note = fine.Note
        };
    }
}