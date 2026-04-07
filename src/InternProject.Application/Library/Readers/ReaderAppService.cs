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
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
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
        private readonly IRepository<LibraryFine, int> _libraryFineRepository;
        private readonly UserManager _userManager;
        public ReaderAppService(
            IRepository<Reader, int> readerRepository, 
            IRepository<BorrowTicket, int> borrowTicketRepository, 
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<Notification, int> notificationRepository,
            IRepository<LibraryFine, int> libraryFineRepository,
            UserManager userManager
            )
        {
            _readerRepository = readerRepository;
            _borrowTicketRepository = borrowTicketRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _notificationRepository = notificationRepository;
            _libraryFineRepository = libraryFineRepository;
            _userManager = userManager;
        }

        [AbpAuthorize("Pages.Readers")]
        public async Task<ReaderDto> GetAsync(EntityDto<int> input)
        {
            return await _readerRepository.GetAll()
                .Where(x => x.Id == input.Id)
                .Select(x => new ReaderDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    DateOfBirth = x.DateOfBirth,
                    Gender = x.Gender,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Address = x.Address,
                    IdCard = x.IdCard,
                    CardNumber = x.CardNumber,
                    CardIssuedDate = x.CardIssuedDate,
                    CardExpiryDate = x.CardExpiryDate,
                    IsActive = x.IsActive
                }).FirstOrDefaultAsync();
        }

        [AbpAuthorize("Pages.Readers")]
        public async Task<PagedResultDto<ReaderDto>> GetListAsync(ReaderInput input)
        {
            var query = _readerRepository.GetAll();

            //  Lọc theo chuỗi tìm kiếm
            if (!string.IsNullOrWhiteSpace(input.Search))
            {
                var keyword = input.Search.ToLower();
                query = query.Where(x =>
                    x.FullName.ToLower().Contains(keyword) ||
                    (x.CardNumber != null && x.CardNumber.ToLower().Contains(keyword))
                );
            }

            // Lọc theo trạng thái
            if (!string.IsNullOrWhiteSpace(input.Status))
            {
                var today = DateTime.Now.Date;
                query = input.Status switch
                {
                    "active" => query.Where(r => r.IsActive && r.CardExpiryDate >= today),
                    "expired" => query.Where(r => r.CardExpiryDate < today),
                    "locked" => query.Where(r => !r.IsActive && r.CardExpiryDate >= today),
                    _ => query
                };
            }

            var totalCount = await query.CountAsync();

            var readers = await query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(r => new ReaderDto
                {
                    Id = r.Id,
                    FullName = r.FullName,
                    DateOfBirth = r.DateOfBirth,
                    Gender = r.Gender,
                    Email = r.Email,
                    PhoneNumber = r.PhoneNumber,
                    Address = r.Address,
                    IdCard = r.IdCard,
                    CardNumber = r.CardNumber,
                    CardIssuedDate = r.CardIssuedDate,
                    CardExpiryDate = r.CardExpiryDate,
                    IsActive = r.IsActive
                }).ToListAsync();

            return new PagedResultDto<ReaderDto>(totalCount, readers);
        }

        // Create Reader
        [AbpAuthorize("Pages.Readers.Create")]
        public async Task CreateAsync(ReaderCreateInput input)
        {
            await CheckDuplicateAsync(
                input.IdCard,
                input.Email,
                input.PhoneNumber
            );
            var count = await _readerRepository.CountAsync();
            var today = DateTime.Now.ToString("yyyyMMdd");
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

            await _readerRepository.InsertAsync(reader);
            await CurrentUnitOfWork.SaveChangesAsync();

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

            var password = "Tv@" + input.DateOfBirth.ToString("ddMMyyyy");

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                throw new UserFriendlyException(
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );

            await _userManager.AddToRoleAsync(user, StaticRoleNames.Tenants.Reader);

            reader.UserId = user.Id;
            await _readerRepository.UpdateAsync(reader);
        }

        //Update info
        [AbpAuthorize("Pages.Readers.Edit")]
        public async Task UpdateInfoAsync(ReaderUpdateInfoInput input)
        {
            await CheckDuplicateAsync(
                input.IdCard,
                input.Email,
                input.PhoneNumber,
                input.Id
            );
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

        //gia hanj
        [AbpAuthorize("Pages.Readers.Edit")]
        public async Task RenewCardAsync(ReaderRenewCardInput input)
        {
            var reader = await _readerRepository.GetAsync(input.Id);
            reader.CardExpiryDate = input.CardExpiryDate;
            reader.IsActive = true; 
            await _readerRepository.UpdateAsync(reader);
        }

        //thay ddooir trangj thais ther (Khoa-ko khoa)
        [AbpAuthorize("Pages.Readers.Edit")]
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

        //Xoas
        [AbpAuthorize("Pages.Readers.Delete")]
        public async Task DeleteAsync(int id)
        {
            await _notificationRepository.DeleteAsync(n => n.ReaderId == id );

            var ticketIds = await _borrowTicketRepository.GetAll()
                .Where(t => t.ReaderId == id )
                .Select(t => t.Id)
                .ToListAsync();
            var detailIds = await _borrowTicketDetailRepository.GetAll()
                .Where(d => ticketIds.Contains(d.BorrowTicketId))
                .Select(d => d.Id)
                .ToListAsync();

            await _libraryFineRepository.DeleteAsync(f =>
                detailIds.Contains(f.BorrowTicketDetailId));

            await _borrowTicketDetailRepository.DeleteAsync(d =>
                ticketIds.Contains(d.BorrowTicketId));

            await _borrowTicketRepository.DeleteAsync(t => t.ReaderId == id);

            await _readerRepository.DeleteAsync(id);
        }

        private async Task CheckDuplicateAsync(string idCard,string email,string phoneNumber,int? ignoreId = null)
        {
            var query = _readerRepository.GetAll();

            if (ignoreId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreId.Value);
            }

            // kiểm tra CCCD
            if (!string.IsNullOrWhiteSpace(idCard))
            {
                var existIdCard = await query.AnyAsync(x => x.IdCard == idCard);
                if (existIdCard)
                    throw new UserFriendlyException("CCCD/CMND đã tồn tại!");
            }

            // kiểm tra Email
            if (!string.IsNullOrWhiteSpace(email))
            {
                var existEmail = await query.AnyAsync(x => x.Email == email);
                if (existEmail)
                    throw new UserFriendlyException("Email đã được sử dụng!");
            }

            // kiểm tra Phone
            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                var existPhone = await query.AnyAsync(x => x.PhoneNumber == phoneNumber);
                if (existPhone)
                    throw new UserFriendlyException("Số điện thoại đã tồn tại!");
            }
        }
    }
}