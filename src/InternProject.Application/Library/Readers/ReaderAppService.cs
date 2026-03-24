using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Authorization.Roles;
using InternProject.Authorization.Users;
using InternProject.Library.Publishers.Dto;
using InternProject.Library.Readers.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Readers
{
    public class ReaderAppService : ApplicationService, IReaderAppService
    {
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<Notification, int> _notificationRepository;
        private readonly IRepository<BookReservation, int> _bookReservationRepository;
        private readonly IRepository<LibraryFine, int> _libraryFineRepository;
        private readonly UserManager _userManager;
        public ReaderAppService(
            IRepository<Reader, int> readerRepository, 
            IRepository<BorrowTicket, int> borrowTicketRepository, 
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<Notification, int> notificationRepository,
            IRepository<BookReservation, int> bookReservationRepository,
            IRepository<LibraryFine, int> libraryFineRepository,
            UserManager userManager
            )
        {
            _readerRepository = readerRepository;
            _borrowTicketRepository = borrowTicketRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _notificationRepository = notificationRepository;
            _bookReservationRepository = bookReservationRepository;
            _libraryFineRepository = libraryFineRepository;
            _userManager = userManager;
        }

        public async Task<ReaderDto> GetAsync(EntityDto<int> input)
        {
            var reader = await _readerRepository.GetAsync(input.Id);
            return new ReaderDto
            {
                Id = reader.Id,
                FullName = reader.FullName,
                DateOfBirth = reader.DateOfBirth,
                Gender = reader.Gender,
                Email = reader.Email,
                PhoneNumber = reader.PhoneNumber,
                Address = reader.Address,
                IdCard = reader.IdCard,
                CardNumber = reader.CardNumber,
                CardIssuedDate = reader.CardIssuedDate,
                CardExpiryDate = reader.CardExpiryDate,
                IsActive = reader.IsActive,
            };
        }

        public async Task<List<ReaderDto>> GetListAsync(ReaderInput input)
        {
            var readers = await _readerRepository.GetAllListAsync();
            if (!string.IsNullOrEmpty(input.Search))
            {
                var searchNormalized = RemoveDiacritics(input.Search.ToLower());
                readers = readers
                    .Where(a => RemoveDiacritics(a.FullName.ToLower()).Contains(searchNormalized)
                             || a.CardNumber.Contains(input.Search)) 
                    .ToList();
            }
            if (!string.IsNullOrEmpty(input.Status))
            {
                if (input.Status == "active")
                    readers = readers
                        .Where(a => a.IsActive && a.CardExpiryDate.Date >= DateTime.Now.Date)
                        .ToList();
                else if (input.Status == "expired")
                    readers = readers
                        .Where(a => a.CardExpiryDate.Date < DateTime.Now.Date)
                        .ToList();
                else if (input.Status == "locked")
                    readers = readers
                        .Where(a => !a.IsActive && a.CardExpiryDate.Date >= DateTime.Now.Date)
                        .ToList();
            }
            return readers.Select(a => new ReaderDto
            {
                Id = a.Id,
                FullName=a.FullName,
                DateOfBirth = a.DateOfBirth,
                Gender = a.Gender,
                Email = a.Email,
                PhoneNumber = a.PhoneNumber,
                Address = a.Address,
                IdCard = a.IdCard,
                CardNumber = a.CardNumber,
                CardIssuedDate= a.CardIssuedDate,
                CardExpiryDate = a.CardExpiryDate,
                IsActive = a.IsActive,
            }).ToList();
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        [AbpAuthorize]
        //public async Task CreateAsync(ReaderCreateInput input)
        //{
        //    var today = DateTime.Now.ToString("yyyyMMdd");
        //    var count = _readerRepository.GetAll().Count();
        //    var cardNumber = $"DG{today}{(count + 1).ToString().PadLeft(3, '0')}";
        //    Reader reader = new Reader()
        //    {
        //        FullName = input.FullName,
        //        DateOfBirth = input.DateOfBirth,
        //        Gender = input.Gender,
        //        Email = input.Email,
        //        PhoneNumber = input.PhoneNumber,
        //        Address = input.Address,
        //        IdCard = input.IdCard,
        //        CardNumber = cardNumber,           
        //        CardIssuedDate = DateTime.Now,
        //        CardExpiryDate = input.CardExpiryDate,
        //        IsActive = input.IsActive,
        //    };
        //    var readerId = await _readerRepository.InsertAndGetIdAsync(reader);
        //    var user = new User
        //    {
        //        TenantId = AbpSession.TenantId,
        //        UserName = cardNumber,
        //        Name = input.FullName,
        //        Surname = "",
        //        EmailAddress = !string.IsNullOrEmpty(input.Email)
        //        ? input.Email
        //        : $"{cardNumber}@library.com",
        //        IsEmailConfirmed = true,
        //        IsActive = true
        //    };
        //    var defaultPassword = input.DateOfBirth.ToString("ddMMyyyy");
        //    await _userManager.CreateAsync(user, defaultPassword);
        //    await _userManager.AddToRoleAsync(user, StaticRoleNames.Tenants.Reader);
        //    reader.UserId = user.Id;

        //    await _readerRepository.UpdateAsync(reader);
        //}
        public async Task CreateAsync(ReaderCreateInput input)
        {
            try
            {
                var today = DateTime.Now.ToString("yyyyMMdd");
                var count = _readerRepository.GetAll().Count();
                var cardNumber = $"DG{today}{(count + 1).ToString().PadLeft(3, '0')}";

                var reader = new Reader
                {
                    FullName = input.FullName,
                    DateOfBirth = input.DateOfBirth,
                    Gender = input.Gender,
                    Email = input.Email,
                    PhoneNumber = input.PhoneNumber,
                    Address = input.Address,
                    IdCard = input.IdCard,
                    CardNumber = cardNumber,
                    CardIssuedDate = DateTime.Now,
                    CardExpiryDate = input.CardExpiryDate,
                    IsActive = input.IsActive
                };

                var readerId = await _readerRepository.InsertAndGetIdAsync(reader);

                var user = new User
                {
                    TenantId = AbpSession.TenantId,
                    UserName = cardNumber,
                    Name = input.FullName,
                    Surname = "",
                    EmailAddress = !string.IsNullOrEmpty(input.Email)
                        ? input.Email
                        : $"{cardNumber}@library.com",
                    IsEmailConfirmed = true,
                    IsActive = true
                };

                var defaultPassword = "Tv@" + input.DateOfBirth.ToString("ddMMyyyy");
                var result = await _userManager.CreateAsync(user, defaultPassword);

                if (!result.Succeeded)
                    throw new UserFriendlyException(string.Join(", ", result.Errors.Select(e => e.Description)));

                await _userManager.AddToRoleAsync(user, StaticRoleNames.Tenants.Reader);

                reader.UserId = user.Id;
                await _readerRepository.UpdateAsync(reader);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message);
            }
        }

        [AbpAuthorize]
        public async Task UpdateInfoAsync(ReaderUpdateInfoInput input)
        {
            var reader = await _readerRepository.GetAsync(input.Id);
            reader.FullName = input.FullName;
            reader.DateOfBirth = input.DateOfBirth;
            reader.Gender = input.Gender;
            reader.PhoneNumber = input.PhoneNumber;
            reader.Email = input.Email;
            reader.Address = input.Address;
            reader.IdCard = input.IdCard;
            await _readerRepository.UpdateAsync(reader);
        }

        [AbpAuthorize]
        public async Task RenewCardAsync(ReaderRenewCardInput input)
        {
            var reader = await _readerRepository.GetAsync(input.Id);
            reader.CardExpiryDate = input.CardExpiryDate;
            reader.IsActive = true; 
            await _readerRepository.UpdateAsync(reader);
        }

        [AbpAuthorize]
        public async Task ChangeStatusAsync(ReaderChangeStatusInput input)
        {
            var reader = await _readerRepository.GetAsync(input.Id);

            if (input.IsActive && reader.CardExpiryDate < DateTime.Now)
            {
                throw new UserFriendlyException("Thẻ đã hết hạn, vui lòng gia hạn trước!");
            }

            reader.IsActive = input.IsActive;
            await _readerRepository.UpdateAsync(reader);
        }

        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            // Xóa Notification
            var notifications = await _notificationRepository
                .GetAllListAsync(n => n.ReaderId == id);
            foreach (var n in notifications)
                await _notificationRepository.DeleteAsync(n);

            // Xóa BookReservation
            var reservations = await _bookReservationRepository
                .GetAllListAsync(r => r.ReaderId == id);
            foreach (var r in reservations)
                await _bookReservationRepository.DeleteAsync(r);

            // Xóa BorrowTicket + Detail + Fine
            var tickets = await _borrowTicketRepository
                .GetAllListAsync(t => t.ReaderId == id);
            foreach (var ticket in tickets)
            {
                var details = await _borrowTicketDetailRepository
                    .GetAllListAsync(d => d.BorrowTicketId == ticket.Id);
                foreach (var detail in details)
                {
                    // Xóa Fine liên quan
                    var fines = await _libraryFineRepository
                        .GetAllListAsync(f => f.BorrowTicketDetailId == detail.Id);
                    foreach (var fine in fines)
                        await _libraryFineRepository.DeleteAsync(fine);

                    await _borrowTicketDetailRepository.DeleteAsync(detail);
                }
                await _borrowTicketRepository.DeleteAsync(ticket);
            }

            await _readerRepository.DeleteAsync(id);
        }

        
    }
}