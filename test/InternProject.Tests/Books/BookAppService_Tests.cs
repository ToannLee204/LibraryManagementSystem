using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library;
using InternProject.Library.Books;
using InternProject.Library.Books.Dto;
using Shouldly;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace InternProject.Tests.Books
{
    public class BookAppService_Tests : InternProjectTestBase
    {
        private readonly IBookAppService _bookAppService;
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<Author, int> _authorRepository;
        private readonly IRepository<Publisher, int> _publisherRepository;
        private readonly IRepository<BookCategory, int> _bookCategoryRepository;
        private readonly IRepository<Category, int> _categoryRepository;

        public BookAppService_Tests()
        {
            _bookAppService = Resolve<IBookAppService>();
            _bookRepository = Resolve<IRepository<Book, int>>();
            _authorRepository = Resolve<IRepository<Author, int>>();
            _publisherRepository = Resolve<IRepository<Publisher, int>>();
            _bookCategoryRepository = Resolve<IRepository<BookCategory, int>>();
            _categoryRepository = Resolve<IRepository<Category, int>>();
        }

        /*
         * Test case 1: Lấy chi tiết sách bằng ID hợp lệ.
         * Giả định: Có 1 cuốn sách đầy đủ Tác giả, NXB, Thể loại. Gọi hàm GetAsync với ID đó.
         * Kỳ vọng: Trả về thông tin sách chứa đầy đủ tên Tác giả, NXB, và danh sách Thể loại (Join thành công).
         */
        [Fact]
        public async Task GetAsync_Should_Return_BookDto_With_Joined_Data()
        {
            int authorId = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Tác giả Get" });
            int publisherId = await _publisherRepository.InsertAndGetIdAsync(new Publisher { Name = "NXB Get" });
            int categoryId = await _categoryRepository.InsertAndGetIdAsync(new Category { Name = "Thể loại Get" });

            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Get", AuthorId = authorId, PublisherId = publisherId });
            await _bookCategoryRepository.InsertAndGetIdAsync(new BookCategory { BookId = bookId, CategoryId = categoryId });

            var result = await _bookAppService.GetAsync(new EntityDto<int>(bookId));

            result.ShouldNotBeNull();
            result.Title.ShouldBe("Sách Get");
            result.AuthorName.ShouldBe("Tác giả Get");
            result.PublisherName.ShouldBe("NXB Get");
            result.CategoryNames.ShouldContain("Thể loại Get");
        }

        /*
         * Test case 2: Bắt lỗi khi tìm sách với ID không tồn tại.
         * Giả định: Gọi hàm GetAsync với ID ảo (999999).
         * Kỳ vọng: Hệ thống văng lỗi UserFriendlyException với thông báo "Không tìm thây sách!".
         */
        [Fact]
        public async Task GetAsync_Should_Throw_Exception_When_Book_Not_Found()
        {
            var exception = await Assert.ThrowsAsync<UserFriendlyException>(async () =>
            {
                await _bookAppService.GetAsync(new EntityDto<int>(999999));
            });
            exception.Message.ShouldContain("Không tìm thây sách!");
        }

        /*
         * Test case 3: Tìm kiếm sách theo từ khóa (Search).
         * Giả định: DB có 2 sách "Dế Mèn" và "Sách Khác". Tìm với từ khóa "dế mèn".
         * Kỳ vọng: Kết quả trả về duy nhất cuốn "Dế Mèn".
         */
        [Fact]
        public async Task GetListAsync_Should_Filter_By_Search_Keyword()
        {
            int authorId = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Tô Hoài" });
            int publisherId = await _publisherRepository.InsertAndGetIdAsync(new Publisher { Name = "Kim Đồng" });

            await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Dế Mèn", ISBN = "ISBN-11", AuthorId = authorId, PublisherId = publisherId });
            await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Khác", ISBN = "ISBN-22", AuthorId = authorId, PublisherId = publisherId });

            var input = new BookInput { Search = "dế mèn", MaxResultCount = 10 };

            var result = await _bookAppService.GetListAsync(input);

            result.Items.Count.ShouldBe(1);
            result.Items.First().Title.ShouldBe("Dế Mèn");
        }

        /*
         * Test case 4: Lọc sách theo mã Tác giả.
         * Giả định: Truyền AuthorId của tác giả số 2 vào bộ lọc.
         * Kỳ vọng: Chỉ lấy ra sách do Tác giả số 2 viết.
         */
        [Fact]
        public async Task GetListAsync_Should_Filter_By_Foreign_Keys()
        {
            int author1 = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Tác giả 1" });
            int author2 = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Tác giả 2" });
            int publisher = await _publisherRepository.InsertAndGetIdAsync(new Publisher { Name = "NXB Chung" });

            await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách A", AuthorId = author1, PublisherId = publisher });
            await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách B", AuthorId = author2, PublisherId = publisher });

            var input = new BookInput { AuthorId = author2, MaxResultCount = 10 };

            var result = await _bookAppService.GetListAsync(input);

            result.Items.Count.ShouldBe(1);
            result.Items.First().Title.ShouldBe("Sách B");
        }

        /*
         * Test case 5: Thêm mới sách kèm danh sách Thể loại.
         * Giả định: Truyền dữ liệu sách hợp lệ và mảng CategoryIds.
         * Kỳ vọng: Lưu thành công vào bảng Book và sinh ra bản ghi mapping trong bảng BookCategory.
         */
        [Fact]
        public async Task CreateAsync_Should_Create_Book_And_Categories()
        {
            int authorId = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Author Create" });
            int publisherId = await _publisherRepository.InsertAndGetIdAsync(new Publisher { Name = "Pub Create" });
            int catId = await _categoryRepository.InsertAndGetIdAsync(new Category { Name = "Cat Create" });

            var input = new BookCreateInput
            {
                Title = "Sách Mới Toanh",
                ISBN = "CREATE-123",
                AuthorId = authorId,
                PublisherId = publisherId,
                CategoryIds = new List<int> { catId }
            };

            await _bookAppService.CreateAsync(input);

            var book = await _bookRepository.FirstOrDefaultAsync(b => b.ISBN == "CREATE-123");
            book.ShouldNotBeNull();

            var mappings = await _bookCategoryRepository.GetAllListAsync(bc => bc.BookId == book.Id);
            mappings.Count.ShouldBe(1);
        }

        /*
         * Test case 6: Bắt lỗi thêm sách trùng mã ISBN.
         * Giả định: Cố tình tạo sách mới có mã ISBN đã có sẵn trong DB.
         * Kỳ vọng: Hệ thống văng lỗi "ISBN đã tồn tại!".
         */
        [Fact]
        public async Task CreateAsync_Should_Throw_Exception_If_ISBN_Exists()
        {
            int authorId = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Author" });
            int publisherId = await _publisherRepository.InsertAndGetIdAsync(new Publisher { Name = "Pub" });

            await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Cuốn 1", ISBN = "TRUNG-NHAU", AuthorId = authorId, PublisherId = publisherId });

            var input = new BookCreateInput { Title = "Cuốn 2", ISBN = "TRUNG-NHAU", AuthorId = authorId, PublisherId = publisherId };

            var exception = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _bookAppService.CreateAsync(input));
            exception.Message.ShouldContain("ISBN đã tồn tại!");
        }

        /*
         * Test case 7: Cập nhật thông tin sách nhưng không đổi mã ISBN.
         * Giả định: Lấy 1 cuốn sách lên sửa tiêu đề, truyền nguyên mã ISBN cũ của nó.
         * Kỳ vọng: Cập nhật thành công, không bị báo lỗi trùng ISBN (do code đã bỏ qua ID của chính nó).
         */
        [Fact]
        public async Task UpdateInfoAsync_Should_Update_And_Ignore_Self_ISBN()
        {
            int authorId = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Author" });
            int publisherId = await _publisherRepository.InsertAndGetIdAsync(new Publisher { Name = "Pub" });

            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Cũ", ISBN = "MY-ISBN", AuthorId = authorId, PublisherId = publisherId });

            var input = new BookUpdateInfoInput { Id = bookId, Title = "Mới", ISBN = "MY-ISBN", AuthorId = authorId, PublisherId = publisherId };

            await _bookAppService.UpdateInfoAsync(input);

            var book = await _bookRepository.GetAsync(bookId);
            book.Title.ShouldBe("Mới");
        }

        /*
         * Test case 8: Bắt lỗi cập nhật sách nhưng lấy mã ISBN của sách khác.
         * Giả định: Sửa ISBN của sách A thành ISBN của sách B đang có trong DB.
         * Kỳ vọng: Hệ thống văng lỗi "ISBN đã tồn tại!".
         */
        [Fact]
        public async Task UpdateInfoAsync_Should_Throw_Exception_If_ISBN_Belongs_To_Other()
        {
            int authorId = await _authorRepository.InsertAndGetIdAsync(new Author { Name = "Author" });
            int publisherId = await _publisherRepository.InsertAndGetIdAsync(new Publisher { Name = "Pub" });

            int book1 = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách 1", ISBN = "ISBN-1", AuthorId = authorId, PublisherId = publisherId });
            int book2 = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách 2", ISBN = "ISBN-2", AuthorId = authorId, PublisherId = publisherId });

            var input = new BookUpdateInfoInput { Id = book1, Title = "Sách 1 Sửa", ISBN = "ISBN-2", AuthorId = authorId, PublisherId = publisherId };

            var exception = await Assert.ThrowsAsync<UserFriendlyException>(async () => await _bookAppService.UpdateInfoAsync(input));
            exception.Message.ShouldContain("ISBN đã tồn tại!");
        }

        /*
         * Test case 9: Cập nhật ảnh bìa sách.
         * Giả định: Truyền đường dẫn ảnh mới vào hàm UpdateCoverAsync.
         * Kỳ vọng: Thuộc tính CoverImage của sách được cập nhật đúng.
         */
        [Fact]
        public async Task UpdateCoverAsync_Should_Update_Cover_Image()
        {
            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Bìa", AuthorId = 1, PublisherId = 1 });

            await _bookAppService.UpdateCoverAsync(new BookUpdateCoverInput { Id = bookId, CoverImage = "anh_bia.png" });

            var book = await _bookRepository.GetAsync(bookId);
            book.CoverImage.ShouldBe("anh_bia.png");
        }

        /*
         * Test case 10: Gỡ ảnh bìa khỏi sách.
         * Giả định: Sách đang có ảnh bìa, gọi hàm RemoveCoverAsync.
         * Kỳ vọng: Thuộc tính CoverImage bị set về null.
         */
        [Fact]
        public async Task RemoveCoverAsync_Should_Set_Cover_To_Null()
        {
            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Bìa", CoverImage = "co_anh.png", AuthorId = 1, PublisherId = 1 });

            await _bookAppService.RemoveCoverAsync(bookId);

            var book = await _bookRepository.GetAsync(bookId);
            book.CoverImage.ShouldBeNull();
        }

        /*
         * Test case 11: Cập nhật thay đổi danh sách Thể loại của sách.
         * Giả định: Sách đang gắn Thể loại A. Gọi hàm đổi sang Thể loại B.
         * Kỳ vọng: Bản ghi mapping với A bị xóa, thay bằng bản ghi mapping với B.
         */
        [Fact]
        public async Task UpdateCategoriesAsync_Should_Replace_Old_Categories_With_New_Ones()
        {
            int catOld = await _categoryRepository.InsertAndGetIdAsync(new Category { Name = "Cũ" });
            int catNew = await _categoryRepository.InsertAndGetIdAsync(new Category { Name = "Mới" });

            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Cat", AuthorId = 1, PublisherId = 1 });
            await _bookCategoryRepository.InsertAndGetIdAsync(new BookCategory { BookId = bookId, CategoryId = catOld });

            await _bookAppService.UpdateCategoriesAsync(new BookUpdateCategoriesInput { Id = bookId, CategoryIds = new List<int> { catNew } });

            var mappings = await _bookCategoryRepository.GetAllListAsync(bc => bc.BookId == bookId);
            mappings.Count.ShouldBe(1);
            mappings.First().CategoryId.ShouldBe(catNew);
        }

        /*
         * Test case 12: Cập nhật số lượng tổng của sách.
         * Giả định: Gọi hàm tăng số lượng sách lên 20.
         * Kỳ vọng: Số lượng được cập nhật thành công.
         */
        [Fact]
        public async Task UpdateTotalBooksAsync_Should_Update_If_Quantity_Is_Positive()
        {
            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách", TotalBooks = 5, AuthorId = 1, PublisherId = 1 });

            await _bookAppService.UpdateTotalBooksAsync(new BookUpdateTotalBooksInput { Id = bookId, TotalBooks = 20 });

            var book = await _bookRepository.GetAsync(bookId);
            book.TotalBooks.ShouldBe(20);
        }

        /*
         * Test case 13: Bắt lỗi cập nhật số lượng sách bị âm.
         * Giả định: Gọi hàm cập nhật số lượng sách thành -1.
         * Kỳ vọng: Văng lỗi "Số lượng không được âm!".
         */
        [Fact]
        public async Task UpdateTotalBooksAsync_Should_Throw_Exception_If_Quantity_Is_Negative()
        {
            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách", TotalBooks = 5, AuthorId = 1, PublisherId = 1 });

            var exception = await Assert.ThrowsAsync<UserFriendlyException>(async () =>
            {
                await _bookAppService.UpdateTotalBooksAsync(new BookUpdateTotalBooksInput { Id = bookId, TotalBooks = -1 });
            });
            exception.Message.ShouldContain("Số lượng không được âm!");
        }

        /*
         * Test case 14: Xóa sách và xóa dữ liệu liên kết.
         * Giả định: Sách đang có liên kết Thể loại. Gọi hàm xóa sách.
         * Kỳ vọng: Sách bị xóa và bản ghi trong bảng BookCategory cũng bị dọn dẹp sạch (Cascade Delete).
         */
        [Fact]
        public async Task DeleteAsync_Should_Delete_Book_And_CategoryMappings()
        {
            int bookId = await _bookRepository.InsertAndGetIdAsync(new Book { Title = "Sách Xóa", AuthorId = 1, PublisherId = 1 });
            int catId = await _categoryRepository.InsertAndGetIdAsync(new Category { Name = "Cat" });
            await _bookCategoryRepository.InsertAndGetIdAsync(new BookCategory { BookId = bookId, CategoryId = catId });

            await _bookAppService.DeleteAsync(bookId);

            var deletedBook = await _bookRepository.FirstOrDefaultAsync(bookId);
            deletedBook.ShouldBeNull();

            var mappings = await _bookCategoryRepository.GetAllListAsync(bc => bc.BookId == bookId);
            mappings.ShouldBeEmpty();
        }
    }
}