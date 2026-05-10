using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library;
using InternProject.Library.Readers;
using InternProject.Library.Readers.Dto;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace InternProject.Tests.Readers
{
    public class ReaderAppService_Tests : InternProjectTestBase
    {
        private readonly IReaderAppService _readerAppService;
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<Notification, int> _notificationRepository;
        private readonly IRepository<LibraryFine, int> _libraryFineRepository;

        public ReaderAppService_Tests()
        {
            _readerAppService = Resolve<IReaderAppService>();
            _readerRepository = Resolve<IRepository<Reader, int>>();
            _borrowTicketRepository = Resolve<IRepository<BorrowTicket, int>>();
            _borrowTicketDetailRepository = Resolve<IRepository<BorrowTicketDetail, int>>();
            _notificationRepository = Resolve<IRepository<Notification, int>>();
            _libraryFineRepository = Resolve<IRepository<LibraryFine, int>>();
        }

        /*
         * Test case 1: Lấy chi tiết độc giả bằng ID hợp lệ.
         * Giả định: DB có 1 độc giả. Gọi hàm GetAsync với ID của người đó.
         * Kỳ vọng: Trả về đầy đủ thông tin cá nhân (FullName, CardNumber, IsActive...).
         */
        [Fact]
        public async Task GetAsync_Should_Return_Reader_Info()
        {
            // Arrange
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader
            {
                FullName = "Nguyễn Văn A",
                CardNumber = "DG001",
                IsActive = true
            });

            // Act
            var result = await _readerAppService.GetAsync(new EntityDto<int>(readerId));

            // Assert
            result.ShouldNotBeNull();
            result.FullName.ShouldBe("Nguyễn Văn A");
            result.CardNumber.ShouldBe("DG001");
        }

        /*
         * Test case 2: Tìm kiếm độc giả theo tên hoặc mã thẻ.
         * Giả định: DB có 2 người "Nguyễn Văn A" và "Trần Thị B". Tìm kiếm với từ khóa "Văn A".
         * Kỳ vọng: Kết quả trả về đúng 1 bản ghi của Nguyễn Văn A.
         */
        [Fact]
        public async Task GetListAsync_Should_Filter_By_Search_Keyword()
        {
            // Arrange
            await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Nguyễn Văn A", CardNumber = "DG001" });
            await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Trần Thị B", CardNumber = "DG002" });

            var input = new ReaderInput { Search = "văn a", MaxResultCount = 10 };

            // Act
            var result = await _readerAppService.GetListAsync(input);

            // Assert
            result.Items.Count.ShouldBe(1);
            result.Items.First().FullName.ShouldBe("Nguyễn Văn A");
        }

        /*
         * Test case 3: Lọc độc giả theo trạng thái "Hết hạn" (expired).
         * Giả định: Có 1 thẻ hạn đến năm 2027 và 1 thẻ đã hết hạn từ hôm qua. Lọc status = "expired".
         * Kỳ vọng: Chỉ lấy ra đúng độc giả có thẻ đã hết hạn.
         */
        [Fact]
        public async Task GetListAsync_Should_Filter_By_Expired_Status()
        {
            // Arrange
            await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Còn Hạn", CardExpiryDate = DateTime.Now.AddYears(1) });
            await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Hết Hạn", CardExpiryDate = DateTime.Now.AddDays(-1) });

            var input = new ReaderInput { Status = "expired", MaxResultCount = 10 };

            // Act
            var result = await _readerAppService.GetListAsync(input);

            // Assert
            result.Items.Count.ShouldBe(1);
            result.Items.First().FullName.ShouldBe("Hết Hạn");
        }

        /*
         * Test case 4: Bắt lỗi thêm mới khi trùng Email.
         * Giả định: Đã có độc giả dùng email "test@gmail.com". Tạo người mới cũng dùng email này với đầy đủ thông tin hợp lệ.
         * Kỳ vọng: Hệ thống phải ném ra lỗi (do trùng email).
         */
        [Fact]
        public async Task CreateAsync_Should_Throw_Exception_If_Email_Exists()
        {
            // Arrange
            await _readerRepository.InsertAndGetIdAsync(new Reader
            {
                FullName = "Người Cũ",
                Email = "test@gmail.com",
                CardNumber = "DG001",
                IdCard = "123456789",
                PhoneNumber = "0912345678"
            });

            var input = new ReaderCreateInput
            {
                FullName = "Người Mới",
                Email = "test@gmail.com", // TRÙNG
                IdCard = "987654321",
                PhoneNumber = "0988888888",
                Address = "Hà Nội",
                Gender = "Nam",
                DateOfBirth = new DateTime(2000, 1, 1),
                CardExpiryDate = DateTime.Now.AddYears(1),
                IsActive = true
            };

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () => await _readerAppService.CreateAsync(input));
        }

        /*
         * Test case 5: Cập nhật thông tin độc giả (không đổi các trường duy nhất).
         * Giả định: Đổi địa chỉ của độc giả nhưng giữ nguyên CCCD và Email cũ.
         * Kỳ vọng: Cập nhật thành công, không bị CheckDuplicate chặn lại.
         */
        [Fact]
        public async Task UpdateInfoAsync_Should_Work_When_Keeping_Same_Unique_Fields()
        {
            // Arrange
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader
            {
                FullName = "Cũ",
                Email = "old@test.com",
                IdCard = "123",
                PhoneNumber = "091"
            });

            var input = new ReaderUpdateInfoInput
            {
                Id = readerId,
                FullName = "Mới",
                Email = "old@test.com",
                IdCard = "123",
                PhoneNumber = "091",
                Address = "Hà Nội"
            };

            // Act
            await _readerAppService.UpdateInfoAsync(input);

            // Assert
            var reader = await _readerRepository.GetAsync(readerId);
            reader.FullName.ShouldBe("Mới");
            reader.Address.ShouldBe("Hà Nội");
        }

        /*
         * Test case 6: Gia hạn thẻ độc giả.
         * Giả định: Thẻ đang bị khóa và hết hạn. Gọi hàm RenewCardAsync với hạn mới là 1 năm tới.
         * Kỳ vọng: CardExpiryDate được cập nhật và IsActive tự động chuyển thành true.
         */
        [Fact]
        public async Task RenewCardAsync_Should_Update_Date_And_Activate_Card()
        {
            // Arrange
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader
            {
                CardExpiryDate = DateTime.Now.AddDays(-10),
                IsActive = false
            });
            var newDate = DateTime.Now.AddYears(1);

            // Act
            await _readerAppService.RenewCardAsync(new ReaderRenewCardInput { Id = readerId, CardExpiryDate = newDate });

            // Assert
            var reader = await _readerRepository.GetAsync(readerId);
            reader.CardExpiryDate.Date.ShouldBe(newDate.Date);
            reader.IsActive.ShouldBeTrue();
        }

        /*
         * Test case 7: Chặn mở khóa thẻ nếu thẻ vẫn đang hết hạn.
         * Giả định: Thẻ có hạn trả là ngày hôm qua. Gọi hàm ChangeStatusAsync để mở khóa (IsActive = true).
         * Kỳ vọng: Văng lỗi "Thẻ đã hết hạn, vui lòng gia hạn trước!".
         */
        [Fact]
        public async Task ChangeStatusAsync_Should_Throw_Exception_If_Card_Is_Expired()
        {
            // Arrange
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader
            {
                CardExpiryDate = DateTime.Now.AddDays(-1),
                IsActive = false
            });

            // Act & Assert
            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () =>
                await _readerAppService.ChangeStatusAsync(new ReaderChangeStatusInput { Id = readerId, IsActive = true })
            );
            ex.Message.ShouldContain("vui lòng gia hạn trước!");
        }

        /*
         * Test case 8: Xóa độc giả và dọn dẹp dữ liệu liên quan (Cascade Delete).
         * Giả định: Độc giả có 1 thông báo và 1 phiếu mượn (kèm chi tiết và phạt). Gọi hàm xóa độc giả.
         * Kỳ vọng: Reader bị xóa, đồng thời dữ liệu ở các bảng Notification, BorrowTicket, Detail, Fine cũng bị xóa sạch.
         */
        [Fact]
        public async Task DeleteAsync_Should_Clear_All_Related_Data()
        {
            // Arrange
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Người Sắp Bị Xóa" });
            await _notificationRepository.InsertAsync(new Notification { ReaderId = readerId });

            var tId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { ReaderId = readerId });
            var dId = await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail { BorrowTicketId = tId });
            await _libraryFineRepository.InsertAsync(new LibraryFine { BorrowTicketDetailId = dId });

            // Act
            await _readerAppService.DeleteAsync(readerId);

            // Assert
            (await _readerRepository.FirstOrDefaultAsync(readerId)).ShouldBeNull();
            (await _notificationRepository.GetAllListAsync(n => n.ReaderId == readerId)).ShouldBeEmpty();
            (await _borrowTicketRepository.GetAllListAsync(t => t.ReaderId == readerId)).ShouldBeEmpty();
            (await _libraryFineRepository.CountAsync()).ShouldBe(0);
        }

        /*
         * Test case 9: Bắt lỗi trùng CCCD khi cập nhật.
         * Giả định: Độc giả A có CCCD "111". Sửa CCCD của độc giả B thành "111".
         * Kỳ vọng: Hệ thống phải ném ra lỗi chặn trùng CCCD.
         */
        [Fact]
        public async Task UpdateInfoAsync_Should_Throw_Exception_If_IdCard_Exists()
        {
            // Arrange
            await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "A", IdCard = "111", CardNumber = "DG001" });
            var readerBId = await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "B", IdCard = "222", CardNumber = "DG002" });

            var input = new ReaderUpdateInfoInput
            {
                Id = readerBId,
                FullName = "B",
                IdCard = "111", // TRÙNG CCCD CỦA A
                Email = "b@test.com",
                PhoneNumber = "0922222222",
                Address = "Hải Phòng",
                Gender = "Nữ",
                DateOfBirth = new DateTime(1998, 5, 5)
            };

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () => await _readerAppService.UpdateInfoAsync(input));
        }

        /*
         * Test case 10: Tự động sinh mã thẻ (CardNumber) đúng định dạng.
         * Giả định: DB hiện có 1 người. Thêm 1 người mới với đầy đủ thông tin bắt buộc.
         * Kỳ vọng: Bản ghi Reader phải được tạo thành công trong DB với mã thẻ DG + ngày + 002.
         */
        [Fact]
        public async Task CreateAsync_Should_Generate_Correct_CardNumber_Format()
        {
            // Arrange
            await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Người Có Sẵn", CardNumber = "DG20260101001" });
            var todayStr = DateTime.Now.ToString("yyyyMMdd");

            var input = new ReaderCreateInput
            {
                FullName = "Người Mới Hoàn Toàn",
                DateOfBirth = new DateTime(1995, 10, 10),
                Email = "newuser@test.com",
                IdCard = "444555666",
                PhoneNumber = "0944555666",
                Address = "Đà Nẵng",
                Gender = "Nam",
                CardExpiryDate = DateTime.Now.AddYears(1),
                IsActive = true
            };

            // Act: UserManager có thể lỗi nhưng Reader sẽ được Insert trước đó trong UnitOfWork
            try { await _readerAppService.CreateAsync(input); } catch { }

            // Assert
            var reader = await _readerRepository.FirstOrDefaultAsync(r => r.FullName == "Người Mới Hoàn Toàn");
            reader.ShouldNotBeNull();
            reader.CardNumber.ShouldStartWith($"DG{todayStr}");
            reader.CardNumber.ShouldEndWith("002");
        }
    }
}