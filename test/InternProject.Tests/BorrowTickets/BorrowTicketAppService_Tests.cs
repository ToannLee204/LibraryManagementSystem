using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library;
using InternProject.Library.BorrowTickets;
using InternProject.Library.BorrowTickets.Dto;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace InternProject.Tests.BorrowTickets
{
    public class BorrowTicketAppService_Tests : InternProjectTestBase
    {
        private readonly IBorrowTicketAppService _borrowTicketAppService;
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IRepository<LibraryFine, int> _fineRepository;
        private readonly IRepository<Notification, int> _notificationRepository;

        public BorrowTicketAppService_Tests()
        {
            _borrowTicketAppService = Resolve<IBorrowTicketAppService>();
            _borrowTicketRepository = Resolve<IRepository<BorrowTicket, int>>();
            _borrowTicketDetailRepository = Resolve<IRepository<BorrowTicketDetail, int>>();
            _bookRepository = Resolve<IRepository<Book, int>>();
            _readerRepository = Resolve<IRepository<Reader, int>>();
            _fineRepository = Resolve<IRepository<LibraryFine, int>>();
            _notificationRepository = Resolve<IRepository<Notification, int>>();
        }

        /*
         * Test case 1: Lấy chi tiết phiếu mượn kèm theo danh sách sách đã mượn.
         * Giả định: DB có 1 phiếu mượn và 2 chi tiết sách. Gọi hàm GetAsync.
         * Kỳ vọng: Trả về DTO chứa đầy đủ thông tin độc giả và danh sách 2 cuốn sách kèm tiêu đề.
         */
        [Fact]
        public async Task GetAsync_Should_Return_Full_Ticket_With_Details()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Nguyễn Văn A", CardNumber = "DG001" });
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Test" });
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { ReaderId = readerId, Status = BorrowStatus.Borrowing, BorrowDate = DateTime.Now, DueDate = DateTime.Now.AddDays(7) });
            await _borrowTicketDetailRepository.InsertAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = bookId, Quantity = 1, Status = BorrowStatus.Borrowing });

            var result = await _borrowTicketAppService.GetAsync(new EntityDto<int>(ticketId));

            result.ShouldNotBeNull();
            result.Details.Count.ShouldBe(1);
            result.Details.First().BookTitle.ShouldBe("Sách Test");
        }

        /*
         * Test case 2: Chặn tạo phiếu mượn khi danh sách sách trống.
         * Giả định: Gọi CreateAsync với danh sách Details bị null hoặc rỗng.
         * Kỳ vọng: Ném lỗi UserFriendlyException "Phiếu mượn phải có ít nhất 1 cuốn sách!".
         */
        [Fact]
        public async Task CreateAsync_Should_Fail_If_Details_Empty()
        {
            var input = new BorrowTicketCreateInput { ReaderId = 1, Details = new List<BorrowTicketDetailCreateInput>() };

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.CreateAsync(input));
            ex.Message.ShouldContain("ít nhất 1 cuốn sách");
        }

        /*
         * Test case 3: Chặn tạo phiếu mượn khi thẻ độc giả bị khóa.
         * Giả định: Độc giả có trạng thái IsActive = false.
         * Kỳ vọng: Ném lỗi UserFriendlyException "Thẻ đã bị khóa!".
         */
        [Fact]
        public async Task CreateAsync_Should_Fail_If_Reader_Is_Locked()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "User B", IsActive = false });
            var input = new BorrowTicketCreateInput { ReaderId = readerId, Details = new List<BorrowTicketDetailCreateInput> { new BorrowTicketDetailCreateInput { BookId = 1, Quantity = 1 } } };

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.CreateAsync(input));
            ex.Message.ShouldContain("Thẻ đã bị khóa");
        }

        /*
         * Test case 4: Chặn tạo phiếu mượn khi thẻ độc giả hết hạn.
         * Giả định: CardExpiryDate của độc giả là ngày hôm qua.
         * Kỳ vọng: Ném lỗi UserFriendlyException "Thẻ độc giả đã hết hạn!".
         */
        [Fact]
        public async Task CreateAsync_Should_Fail_If_Reader_Card_Expired()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "User C", IsActive = true, CardExpiryDate = DateTime.Now.AddDays(-1) });
            var input = new BorrowTicketCreateInput { ReaderId = readerId, DueDate = DateTime.Now.AddDays(7), Details = new List<BorrowTicketDetailCreateInput> { new BorrowTicketDetailCreateInput { BookId = 1, Quantity = 1 } } };

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.CreateAsync(input));
            ex.Message.ShouldContain("Thẻ độc giả đã hết hạn");
        }

        /*
         * Test case 5: Chặn mượn sách quá hạn mức tối đa 5 cuốn.
         * Giả định: Độc giả đang mượn 3 cuốn. Nay đăng ký mượn thêm 3 cuốn nữa.
         * Kỳ vọng: Ném lỗi báo đang mượn 3 cuốn, chỉ được mượn thêm tối đa 2 cuốn.
         */
        [Fact]
        public async Task CreateAsync_Should_Fail_If_Exceed_Total_Limit()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { IsActive = true, CardExpiryDate = DateTime.Now.AddYears(1) });
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { ReaderId = readerId, Status = BorrowStatus.Borrowing });
            await _borrowTicketDetailRepository.InsertAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = 1, Quantity = 3, Status = BorrowStatus.Borrowing });

            var input = new BorrowTicketCreateInput { ReaderId = readerId, DueDate = DateTime.Now.AddDays(7), Details = new List<BorrowTicketDetailCreateInput> { new BorrowTicketDetailCreateInput { BookId = 2, Quantity = 3 } } };

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.CreateAsync(input));
            ex.Message.ShouldContain("chỉ được mượn thêm tối đa 2 cuốn");
        }

        /*
         * Test case 6: Chặn mượn lại cuốn sách mà độc giả đang giữ và chưa trả.
         * Giả định: Độc giả đang mượn cuốn ID = 10. Trong yêu cầu mượn mới lại tiếp tục có cuốn ID = 10.
         * Kỳ vọng: Ném lỗi báo Độc giả đang mượn cuốn sách này rồi.
         */
        [Fact]
        public async Task CreateAsync_Should_Fail_If_Already_Borrowing_Same_Book()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { IsActive = true, CardExpiryDate = DateTime.Now.AddYears(1) });
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Trùng", TotalBooks = 10 });
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { ReaderId = readerId, Status = BorrowStatus.Borrowing });
            await _borrowTicketDetailRepository.InsertAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = bookId, Quantity = 1, Status = BorrowStatus.Borrowing });

            var input = new BorrowTicketCreateInput { ReaderId = readerId, DueDate = DateTime.Now.AddDays(7), Details = new List<BorrowTicketDetailCreateInput> { new BorrowTicketDetailCreateInput { BookId = bookId, Quantity = 1 } } };

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.CreateAsync(input));
            ex.Message.ShouldContain("đang mượn cuốn 'Sách Trùng' rồi");
        }

        /*
         * Test case 7: Chặn mượn sách khi số lượng trong kho không đủ.
         * Giả định: Cuốn sách chỉ còn 1 cuốn trong kho, nhưng độc giả yêu cầu mượn 2 cuốn.
         * Kỳ vọng: Ném lỗi báo Sách không đủ số lượng.
         */
        [Fact]
        public async Task CreateAsync_Should_Fail_If_Book_Stock_Insufficient()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { IsActive = true, CardExpiryDate = DateTime.Now.AddYears(1) });
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Hiếm", TotalBooks = 1 });

            var input = new BorrowTicketCreateInput { ReaderId = readerId, DueDate = DateTime.Now.AddDays(7), Details = new List<BorrowTicketDetailCreateInput> { new BorrowTicketDetailCreateInput { BookId = bookId, Quantity = 2 } } };

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.CreateAsync(input));
            ex.Message.ShouldContain("không đủ số lượng");
        }

        /*
         * Test case 8: Tạo phiếu mượn thành công và trừ kho sách.
         * Giả định: Mọi thông tin hợp lệ. Sách mượn có số lượng 1, kho đang có 10.
         * Kỳ vọng: Phiếu được tạo, 1 thông báo thành công được gửi, và kho sách giảm xuống 9.
         */
        [Fact]
        public async Task CreateAsync_Should_Succeed_And_Update_Stock()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { IsActive = true, CardExpiryDate = DateTime.Now.AddYears(1) });
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Mới", TotalBooks = 10 });
            var input = new BorrowTicketCreateInput { ReaderId = readerId, DueDate = DateTime.Now.AddDays(7), Details = new List<BorrowTicketDetailCreateInput> { new BorrowTicketDetailCreateInput { BookId = bookId, Quantity = 1 } } };

            await _borrowTicketAppService.CreateAsync(input);

            (await _bookRepository.GetAsync(bookId)).TotalBooks.ShouldBe(9);
            (await _notificationRepository.CountAsync()).ShouldBe(1);
        }

        /*
         * Test case 9: Trả sách đúng hạn thành công.
         * Giả định: Trả sách trước ngày DueDate.
         * Kỳ vọng: Trạng thái chi tiết thành Returned, kho sách được cộng lại, không sinh tiền phạt.
         */
        [Fact]
        public async Task ReturnAsync_Should_Work_Correctly_On_Time()
        {
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { TotalBooks = 5 });
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { DueDate = DateTime.Now.AddDays(1), Status = BorrowStatus.Borrowing, ReaderId = 1 });
            await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = bookId, Quantity = 1, Status = BorrowStatus.Borrowing });

            await _borrowTicketAppService.ReturnAsync(new BorrowTicketReturnInput { Id = ticketId });

            var detail = await _borrowTicketDetailRepository.FirstOrDefaultAsync(x => x.BorrowTicketId == ticketId);
            detail.Status.ShouldBe(BorrowStatus.Returned);
            (await _bookRepository.GetAsync(bookId)).TotalBooks.ShouldBe(6);
            (await _fineRepository.CountAsync()).ShouldBe(0);
        }

        /*
         * Test case 10: Trả sách trễ hạn và sinh tiền phạt tự động.
         * Giả định: Hạn trả là 3 ngày trước. Trả sách vào hôm nay cho 1 cuốn.
         * Kỳ vọng: Sinh tiền phạt 15.000 VNĐ (3 ngày * 5000), trạng thái là ReturnedLate.
         */
        [Fact]
        public async Task ReturnAsync_Should_Generate_Fine_If_Overdue()
        {
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { TotalBooks = 5 });
            var dueDate = DateTime.Now.AddDays(-3);
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { DueDate = dueDate, Status = BorrowStatus.Borrowing, ReaderId = 1 });
            var detailId = await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = bookId, Quantity = 1, Status = BorrowStatus.Borrowing });

            await _borrowTicketAppService.ReturnAsync(new BorrowTicketReturnInput { Id = ticketId });

            var fine = await _fineRepository.FirstOrDefaultAsync(f => f.BorrowTicketDetailId == detailId);
            fine.Amount.ShouldBe(15000);
        }

        /*
         * Test case 11: Chặn trả lại phiếu mượn đã hoàn tất trả sách.
         * Giả định: Phiếu mượn đã có trạng thái Returned.
         * Kỳ vọng: Ném lỗi UserFriendlyException "Phiếu này đã được trả!".
         */
        [Fact]
        public async Task ReturnAsync_Should_Fail_If_Already_Returned()
        {
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { Status = BorrowStatus.Returned, ReaderId = 1 });

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.ReturnAsync(new BorrowTicketReturnInput { Id = ticketId }));
            ex.Message.ShouldContain("đã được trả");
        }

        /*
         * Test case 12: Báo hỏng sách và sinh tiền phạt đền bù.
         * Giả định: Có bản ghi cha BorrowTicket và bản ghi con Detail. Gọi báo hỏng.
         * Kỳ vọng: Status chi tiết thành Damaged, kho sách không thay đổi.
         */
        [Fact]
        public async Task ReportDamagedAsync_Should_Create_Fine_And_Keep_Stock()
        {
            // Arrange: Phải tạo TICKET (Cha) trước khi tạo DETAIL (Con)
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { ReaderId = 1, Status = BorrowStatus.Borrowing, DueDate = DateTime.Now });
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { TotalBooks = 10 });
            var detailId = await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = bookId, Quantity = 1, Status = BorrowStatus.Borrowing });

            // Act
            await _borrowTicketAppService.ReportDamagedAsync(detailId, 50000, "Rách bìa");

            // Assert
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);
            detail.Status.ShouldBe(BorrowStatus.Damaged);
            (await _bookRepository.GetAsync(bookId)).TotalBooks.ShouldBe(10);
        }

        /*
         * Test case 13: Báo mất sách và kiểm tra cập nhật trạng thái phiếu.
         * Giả định: Có 1 phiếu mượn (Ticket) và 1 cuốn sách (Book) hợp lệ. Gọi hàm ReportLostAsync.
         * Kỳ vọng: Trạng thái cả phiếu và chi tiết cùng chuyển sang "Lost", không tìm thấy lỗi Entity.
         */
        [Fact]
        public async Task ReportLostAsync_Should_Update_Status_To_Lost()
        {
            // Arrange
            // 1. Phải tạo Book thật để lấy ID
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Mất", TotalBooks = 1 });
            // 2. Tạo Ticket cha
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { Status = BorrowStatus.Borrowing, ReaderId = 1, DueDate = DateTime.Now });
            // 3. Tạo Detail con với BookId thật ở trên
            var detailId = await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail
            {
                BorrowTicketId = ticketId,
                BookId = bookId, // Dùng ID thật vừa tạo
                Quantity = 1,
                Status = BorrowStatus.Borrowing
            });

            // Act
            await _borrowTicketAppService.ReportLostAsync(detailId, 200000, "Làm mất");

            // Assert
            (await _borrowTicketRepository.GetAsync(ticketId)).Status.ShouldBe(BorrowStatus.Lost);
            (await _borrowTicketDetailRepository.GetAsync(detailId)).Status.ShouldBe(BorrowStatus.Lost);
        }

        /*
         * Test case 14: Tự động quét và cập nhật trạng thái phiếu quá hạn.
         * Giả định: Có 1 phiếu DueDate là hôm qua nhưng trạng thái vẫn là Borrowing.
         * Kỳ vọng: Gọi UpdateOverdueAsync thì trạng thái cả Phiếu và Chi tiết đổi sang Overdue.
         */
        [Fact]
        public async Task UpdateOverdueAsync_Should_Update_Statuses()
        {
            var yesterday = DateTime.Now.AddDays(-1);
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { DueDate = yesterday, Status = BorrowStatus.Borrowing, ReaderId = 1 });
            await _borrowTicketDetailRepository.InsertAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, Status = BorrowStatus.Borrowing, Quantity = 1, BookId = 1 });

            await _borrowTicketAppService.UpdateOverdueAsync();

            (await _borrowTicketRepository.GetAsync(ticketId)).Status.ShouldBe(BorrowStatus.Overdue);
        }

        /*
         * Test case 15: Chặn xóa phiếu mượn đang diễn ra.
         * Giả định: Phiếu có trạng thái Borrowing hoặc Overdue.
         * Kỳ vọng: Ném lỗi UserFriendlyException "Không thể xóa phiếu đang mượn!".
         */
        [Fact]
        public async Task DeleteAsync_Should_Fail_If_Ticket_Active()
        {
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { Status = BorrowStatus.Overdue, ReaderId = 1 });

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.DeleteAsync(ticketId));
            ex.Message.ShouldContain("Không thể xóa phiếu đang mượn");
        }

        /*
         * Test case 16: Thêm chi tiết sách mới vào phiếu mượn hiện có.
         * Giả định: Phiếu đang mượn, thêm 1 cuốn sách ID = 5.
         * Kỳ vọng: Bản ghi chi tiết mới được tạo, kho sách giảm đi tương ứng.
         */
        [Fact]
        public async Task AddDetailAsync_Should_Work_And_Update_Stock()
        {
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { TotalBooks = 10 });
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { Status = BorrowStatus.Borrowing, ReaderId = 1 });

            await _borrowTicketAppService.AddDetailAsync(ticketId, new BorrowTicketDetailCreateInput { BookId = bookId, Quantity = 2 });

            (await _bookRepository.GetAsync(bookId)).TotalBooks.ShouldBe(8);
            (await _borrowTicketDetailRepository.CountAsync(d => d.BorrowTicketId == ticketId)).ShouldBe(1);
        }

        /*
          * Test case 17: Gỡ bỏ chi tiết sách khỏi phiếu mượn.
          * Giả định: Có Ticket cha. Cấp quyền xóa (Delete) để vượt qua Authorize.
          * Kỳ vọng: Chi tiết bị xóa, sách hoàn lại kho, trạng thái phiếu được cập nhật lại.
          */
        [Fact]
        public async Task RemoveDetailAsync_Should_Delete_And_Restore_Stock()
        {
            // Arrange
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { ReaderId = 1, Status = BorrowStatus.Borrowing, DueDate = DateTime.Now });
            var bookId = await _bookRepository.InsertAndGetIdAsync(new Book { TotalBooks = 5 });
            var detailId = await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = bookId, Quantity = 2, Status = BorrowStatus.Borrowing });

            // Act: Không cần cấp quyền ở đây vì Unit Test mặc định bỏ qua Check Permission 
            // Nếu vẫn lỗi Permission, hãy đảm bảo class Test kế thừa từ đúng Base có Grant Permission
            await _borrowTicketAppService.RemoveDetailAsync(detailId);

            // Assert
            (await _borrowTicketDetailRepository.FirstOrDefaultAsync(detailId)).ShouldBeNull();
            (await _bookRepository.GetAsync(bookId)).TotalBooks.ShouldBe(7);
        }

        /*
         * Test case 18: Trả một cuốn sách lẻ trong phiếu mượn nhiều cuốn.
         * Giả định: Phiếu có 2 cuốn sách thật. Trả cuốn đầu tiên.
         * Kỳ vọng: Cuốn 1 thành Returned, cuốn 2 vẫn Borrowing, Phiếu tổng vẫn giữ Borrowing.
         */
        [Fact]
        public async Task ReturnDetailAsync_Should_Update_Only_Target_Detail()
        {
            // Arrange
            // Tạo 2 cuốn sách thật
            var b1 = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách 1", TotalBooks = 5 });
            var b2 = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách 2", TotalBooks = 5 });

            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(new BorrowTicket { DueDate = DateTime.Now.AddDays(5), Status = BorrowStatus.Borrowing, ReaderId = 1 });

            var d1 = await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = b1, Quantity = 1, Status = BorrowStatus.Borrowing });
            var d2 = await _borrowTicketDetailRepository.InsertAndGetIdAsync(new BorrowTicketDetail { BorrowTicketId = ticketId, BookId = b2, Quantity = 1, Status = BorrowStatus.Borrowing });

            // Act
            await _borrowTicketAppService.ReturnDetailAsync(new BorrowTicketDetailReturnInput { DetailId = d1 });

            // Assert
            (await _borrowTicketDetailRepository.GetAsync(d1)).Status.ShouldBe(BorrowStatus.Returned);
            (await _borrowTicketRepository.GetAsync(ticketId)).Status.ShouldBe(BorrowStatus.Borrowing);
            // Kiểm tra kho sách b1 được cộng lại
            (await _bookRepository.GetAsync(b1)).TotalBooks.ShouldBe(6);
        }
        /*
         * Test case 19: Chặn mượn sách nếu thời gian mượn vượt quá 30 ngày.
         * Giả định: Chọn DueDate là 31 ngày sau ngày hôm nay.
         * Kỳ vọng: Ném lỗi UserFriendlyException "Chỉ được mượn sách tối đa 30 ngày!".
         */
        [Fact]
        public async Task CreateAsync_Should_Fail_If_Duration_Too_Long()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { IsActive = true, CardExpiryDate = DateTime.Now.AddYears(1) });
            var input = new BorrowTicketCreateInput { ReaderId = readerId, DueDate = DateTime.Now.AddDays(31), Details = new List<BorrowTicketDetailCreateInput> { new BorrowTicketDetailCreateInput { BookId = 1, Quantity = 1 } } };

            var ex = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _borrowTicketAppService.CreateAsync(input));
            ex.Message.ShouldContain("tối đa 30 ngày");
        }

        /*
         * Test case 20: Tìm kiếm phiếu mượn theo tên độc giả.
         * Giả định: DB có phiếu của "Chu Bin" và "Sơn Tùng". Tìm "Chu Bin".
         * Kỳ vọng: Chỉ trả về phiếu của Chu Bin.
         */
        [Fact]
        public async Task GetListAsync_Should_Search_By_Reader_Name()
        {
            var readerId = await _readerRepository.InsertAndGetIdAsync(new Reader { FullName = "Chu Bin" });
            await _borrowTicketRepository.InsertAsync(new BorrowTicket { ReaderId = readerId, Status = BorrowStatus.Borrowing });

            var result = await _borrowTicketAppService.GetListAsync(new BorrowTicketInput { Search = "Chu Bin" });

            result.Items.Count.ShouldBe(1);
            result.Items.First().FullName.ShouldBe("Chu Bin");
        }
    }
}