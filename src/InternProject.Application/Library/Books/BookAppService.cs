using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library.Books.Dto;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InternProject.Library.Books
{
    public class BookAppService : ApplicationService, IBookAppService
    {
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<Author, int> _authorRepository;
        private readonly IRepository<Publisher, int> _publisherRepository;
        private readonly IRepository<BookCategory, int> _bookCategoryRepository;
        private readonly IRepository<Category, int> _categoryRepository;
        public BookAppService(
            IRepository<Book, int> bookRepository,
            IRepository<Author, int> authorRepository,
            IRepository<Publisher, int> publisherRepository,
            IRepository<BookCategory, int> bookCategoryRepository,
            IRepository<Category, int> categoryRepository
            )
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _publisherRepository = publisherRepository;
            _bookCategoryRepository = bookCategoryRepository;
            _categoryRepository = categoryRepository;
        }

        // GET = id
        [AbpAuthorize("Pages.Books.View")]
        public async Task<BookDto> GetAsync(EntityDto<int> input)
        {
            /////
            var query =
                from b in _bookRepository.GetAll().Where(x => x.Id == input.Id)
                join a in _authorRepository.GetAll() on b.AuthorId equals a.Id
                join p in _publisherRepository.GetAll() on b.PublisherId equals p.Id
                select new
                {
                    b,
                    AuthorName = a.Name,
                    PublisherName = p.Name
                };

            var data = await query.FirstOrDefaultAsync();

            if ( data == null )
            {
                throw new UserFriendlyException("Không tìm thây sách!");
            }

            var categoryNames = 
                await (from bc in _bookCategoryRepository.GetAll()
                       join c in _categoryRepository.GetAll() on bc.CategoryId equals c.Id
                       where bc.BookId == input.Id
                       select c.Name).ToListAsync();

            return new BookDto
            {
                Id = data.b.Id,
                Title = data.b.Title,
                Description = data.b.Description,
                ISBN = data.b.ISBN,
                AuthorId = data.b.AuthorId,
                AuthorName = data.AuthorName,
                PublisherId = data.b.PublisherId,
                PublisherName = data.PublisherName,
                PublishYear = data.b.PublishYear,
                TotalBooks = data.b.TotalBooks,
                CoverImage = data.b.CoverImage,
                CategoryNames = categoryNames
            };
        }

        // GET list
        [AbpAuthorize("Pages.Books.View")]
        public async Task<ListResultDto<BookDto>> GetListAsync(BookInput input)
        {
            var query =
                from b in _bookRepository.GetAll()
                join a in _authorRepository.GetAll() on b.AuthorId equals a.Id
                join p in _publisherRepository.GetAll() on b.PublisherId equals p.Id
                select new
                {
                    b,
                    AuthorName = a.Name,
                    PublisherName = p.Name
                };

            if (!string.IsNullOrWhiteSpace(input.Search))
            {
                var keyword = input.Search.ToLower();

                query = query.Where(x =>
                    x.b.Title.ToLower().Contains(keyword) ||
                    (x.b.ISBN != null && x.b.ISBN.ToLower().Contains(keyword)) ||
                    x.AuthorName.ToLower().Contains(keyword) ||
                    x.b.BookCategories.Any(bc =>
                        bc.Category.Name.ToLower().Contains(keyword)
                    )
                );
            }

            if (input.AuthorId.HasValue)
            {
                query = query.Where(x => x.b.AuthorId == input.AuthorId.Value);
            }

            if (input.PublisherId.HasValue)
            {
                query = query.Where(x => x.b.PublisherId == input.PublisherId.Value);
            }

            if (input.CategoryId.HasValue)
            {
                query = query.Where(x => x.b.BookCategories.Any(bc => bc.CategoryId == input.CategoryId.Value));
            }

            var totalCount = await query.CountAsync();
            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? "Title Desc" : input.Sorting;

            sorting = sorting.Replace("Title", "b.Title")
                             .Replace("PublishYear", "b.PublishYear")
                             .Replace("TotalBooks", "b.TotalBooks");

            var books = await query
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();


            var bookIds = books.Select(x => x.b.Id).ToList();

            var categoryLookup =
                await (from bc in _bookCategoryRepository.GetAll()
                       join c in _categoryRepository.GetAll()
                       on bc.CategoryId equals c.Id
                       where bookIds.Contains(bc.BookId)
                       select new { bc.BookId, c.Name })
                       .ToListAsync();

            var bookDtos = books.Select(x => new BookDto
            {
                Id = x.b.Id,
                Title = x.b.Title,
                Description = x.b.Description,
                ISBN = x.b.ISBN,
                AuthorId = x.b.AuthorId,
                AuthorName = x.AuthorName,
                PublisherId = x.b.PublisherId,
                PublisherName = x.PublisherName,
                PublishYear = x.b.PublishYear,
                TotalBooks = x.b.TotalBooks,
                CoverImage = x.b.CoverImage,
                CategoryNames = categoryLookup
                    .Where(c => c.BookId == x.b.Id)
                    .Select(c => c.Name)
                    .ToList()
            }).ToList();

            return new PagedResultDto<BookDto>(totalCount, bookDtos);
        }

        // CREATE
        [AbpAuthorize("Pages.Books.Create")]
        public async Task CreateAsync(BookCreateInput input)
        {
            await CheckDuplicateAsync(input.ISBN );
            var book = new Book
            {
                Title = input.Title,
                Description = input.Description,
                ISBN = input.ISBN,
                AuthorId = input.AuthorId,
                PublisherId = input.PublisherId,
                PublishYear = input.PublishYear,
                TotalBooks = input.TotalBooks,
                CoverImage = input.CoverImage
            };

            var bookId = await _bookRepository.InsertAndGetIdAsync(book);

            // Thêm thể loại
            if (input.CategoryIds != null && input.CategoryIds.Any())
            {
                foreach (var categoryId in input.CategoryIds)
                {
                    await _bookCategoryRepository.InsertAsync(new BookCategory
                    {
                        BookId = bookId,
                        CategoryId = categoryId
                    });
                }
            }
        }

        // UPDATE info
        [AbpAuthorize("Pages.Books.Edit")]

        public async Task UpdateInfoAsync(BookUpdateInfoInput input)
        {
            await CheckDuplicateAsync(input.ISBN,input.Id);
            var book = await _bookRepository.GetAsync(input.Id);
            book.Title = input.Title;
            book.Description = input.Description;
            book.ISBN = input.ISBN;
            book.AuthorId = input.AuthorId;
            book.PublisherId = input.PublisherId;
            book.PublishYear = input.PublishYear;
            book.TotalBooks = input.TotalBooks;
            await _bookRepository.UpdateAsync(book);
        }

        // UPDATE anh bia
        [AbpAuthorize("Pages.Books.Edit")]

        public async Task UpdateCoverAsync(BookUpdateCoverInput input)
        {
            var book = await _bookRepository.GetAsync(input.Id);
            book.CoverImage = input.CoverImage;
            await _bookRepository.UpdateAsync(book);
        }

        // UPDATE the loai
        [AbpAuthorize("Pages.Books.Edit")]

        public async Task UpdateCategoriesAsync(BookUpdateCategoriesInput input)
        {
            // Xóa thể loại cũ
            var oldCategories = await _bookCategoryRepository
                .GetAllListAsync(bc => bc.BookId == input.Id);
            foreach (var old in oldCategories)
                await _bookCategoryRepository.DeleteAsync(old);

            // Thêm thể loại mới
            foreach (var categoryId in input.CategoryIds)
            {
                await _bookCategoryRepository.InsertAsync(new BookCategory
                {
                    BookId = input.Id,
                    CategoryId = categoryId
                });
            }
        }

        // UPDATE tong sach
        [AbpAuthorize("Pages.Books.Edit")]

        public async Task UpdateTotalBooksAsync(BookUpdateTotalBooksInput input)
        {
            var book = await _bookRepository.GetAsync(input.Id);

            if (input.TotalBooks < 0)
                throw new UserFriendlyException("Số lượng không được âm!");

            book.TotalBooks = input.TotalBooks;
            await _bookRepository.UpdateAsync(book);
        }

        // Xóa sách -> Xóa BookCategory liên quan 

        [AbpAuthorize("Pages.Books.Delete")]
        public async Task DeleteAsync(int id)
        {
            await _bookCategoryRepository.DeleteAsync(bc => bc.BookId == id);
            await _bookRepository.DeleteAsync(id);
        }

        // Gỡ ảnh bìa
        [AbpAuthorize("Pages.Books.Edit")]

        public async Task RemoveCoverAsync(int id)
        {
            var book = await _bookRepository.GetAsync(id);
            book.CoverImage = null;
            await _bookRepository.UpdateAsync(book);
        }

        private async Task CheckDuplicateAsync(string ISBN,int? ignoreId = null)
        {
            var query = _bookRepository.GetAll();

            if (ignoreId.HasValue)
            {
                query = query.Where(x => x.Id != ignoreId.Value);
            }


            if (!string.IsNullOrWhiteSpace(ISBN))
            {
                var existISBN = await query.AnyAsync(x => x.ISBN == ISBN);
                if (existISBN)
                    throw new UserFriendlyException("ISBN đã tồn tại!");
            }
        }
    }
}