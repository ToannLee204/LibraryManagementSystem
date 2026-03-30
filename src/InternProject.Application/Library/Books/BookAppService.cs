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
using System.Text;
using System.Threading.Tasks;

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
        public async Task<BookDto> GetAsync(EntityDto<int> input)
        {
            //var book = await _bookRepository.GetAsync(input.Id);
            //var author = await _authorRepository.GetAsync(book.AuthorId);
            //var publisher = await _publisherRepository.GetAsync(book.PublisherId);
            //var bookCategories = await _bookCategoryRepository
            //    .GetAllListAsync(bc => bc.BookId == book.Id);
            //var categories = await _categoryRepository.GetAllListAsync();

            //return new BookDto
            //{
            //    Id = book.Id,
            //    Title = book.Title,
            //    Description = book.Description,
            //    ISBN = book.ISBN,
            //    AuthorId = book.AuthorId,
            //    AuthorName = author.Name,
            //    PublisherId = book.PublisherId,
            //    PublisherName = publisher.Name,
            //    PublishYear = book.PublishYear,
            //    TotalBooks = book.TotalBooks,
            //    CoverImage = book.CoverImage,
            //    CategoryNames = categories
            //        .Where(c => bookCategories.Any(bc => bc.CategoryId == c.Id))
            //        .Select(c => c.Name)
            //        .ToList()
            //};
            var query =
                from b in _bookRepository.GetAll()
                join a in _authorRepository.GetAll() on b.AuthorId equals a.Id
                join p in _publisherRepository.GetAll() on b.PublisherId equals p.Id
                where b.Id == input.Id
                select new
                {
                    b,
                    AuthorName = a.Name,
                    PublisherName = p.Name
                };

            var data = await query.FirstOrDefaultAsync();

            if( data == null )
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
        public async Task<List<BookDto>> GetListAsync(BookInput input)
        {
            //var books = await _bookRepository.GetAllListAsync();
            //var authors = await _authorRepository.GetAllListAsync();
            //var publishers = await _publisherRepository.GetAllListAsync();
            //var bookCategories = await _bookCategoryRepository.GetAllListAsync();
            //var categories = await _categoryRepository.GetAllListAsync();

            //// search
            //if (!string.IsNullOrEmpty(input.Search))
            //{
            //    var searchNormalized = RemoveDiacritics(input.Search.ToLower());
            //    books = books
            //        .Where(b => RemoveDiacritics(b.Title.ToLower()).Contains(searchNormalized)
            //                 || (b.ISBN != null && b.ISBN.Contains(input.Search)))
            //        .ToList();
            //}

            //// Lọc = tác giả
            //if (input.AuthorId.HasValue)
            //{
            //    books = books
            //        .Where(b => b.AuthorId == input.AuthorId.Value)
            //        .ToList();
            //}

            //// Lọc = nhà xuất bản
            //if (input.PublisherId.HasValue)
            //{
            //    books = books
            //        .Where(b => b.PublisherId == input.PublisherId.Value)
            //        .ToList();
            //}

            //// Lọc = thể loại
            //if (input.CategoryId.HasValue)
            //{
            //    var bookIdsInCategory = bookCategories
            //        .Where(bc => bc.CategoryId == input.CategoryId.Value)
            //        .Select(bc => bc.BookId)
            //        .ToList();
            //    books = books
            //        .Where(b => bookIdsInCategory.Contains(b.Id))
            //        .ToList();
            //}

            //return books.Select(b => new BookDto
            //{
            //    Id = b.Id,
            //    Title = b.Title,
            //    Description = b.Description,
            //    ISBN = b.ISBN,
            //    AuthorId = b.AuthorId,
            //    AuthorName = authors.FirstOrDefault(a => a.Id == b.AuthorId)?.Name,
            //    PublisherId = b.PublisherId,
            //    PublisherName = publishers.FirstOrDefault(p => p.Id == b.PublisherId)?.Name,
            //    PublishYear = b.PublishYear,
            //    TotalBooks = b.TotalBooks,
            //    CoverImage = b.CoverImage,
            //    CategoryNames = categories
            //        .Where(c => bookCategories.Any(bc => bc.BookId == b.Id && bc.CategoryId == c.Id))
            //        .Select(c => c.Name)
            //        .ToList()
            //}).ToList();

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
                query = query.Where(x =>
                    EF.Functions.Collate(
                        x.b.Title,
                        "SQL_Latin1_General_CP1_CI_AI"
                    ).Contains(input.Search)
                    ||
                    (x.b.ISBN != null && x.b.ISBN.Contains(input.Search))
                );
            }

            //Filter author
            if (input.AuthorId.HasValue)
                query = query.Where(x => x.b.AuthorId == input.AuthorId);
            //Filter publisher
            if(input.PublisherId.HasValue)
                query = query.Where(x => x.b.PublisherId == input.PublisherId);
            // Filter category
            if (input.CategoryId.HasValue)
            {
                query =
                    from q in query
                    join bc in _bookCategoryRepository.GetAll()
                        on q.b.Id equals bc.BookId
                    where bc.CategoryId == input.CategoryId
                    select q;
            }

            //Sap xe , lay tieu de sach
            var books = await query
                .OrderBy(x => x.b.Title)
                .ToListAsync();

            var bookIds = books.Select(x => x.b.Id).ToList();

            var categoryLookup = 
                await (from bc in _bookCategoryRepository.GetAll()
                       join c in _categoryRepository.GetAll()
                       on  bc.CategoryId equals c.Id
                       where bookIds.Contains(bc.BookId)
                       select new {bc.BookId,c.Name})
                       .ToListAsync();

            return books.Select(x => new BookDto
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
        }

        // CREATE
        [AbpAuthorize]
        public async Task CreateAsync(BookCreateInput input)
        {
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
        [AbpAuthorize]
        public async Task UpdateInfoAsync(BookUpdateInfoInput input)
        {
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
        [AbpAuthorize]
        public async Task UpdateCoverAsync(BookUpdateCoverInput input)
        {
            var book = await _bookRepository.GetAsync(input.Id);
            book.CoverImage = input.CoverImage;
            await _bookRepository.UpdateAsync(book);
        }

        // UPDATE the loai
        [AbpAuthorize]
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
        [AbpAuthorize]
        public async Task UpdateTotalBooksAsync(BookUpdateTotalBooksInput input)
        {
            var book = await _bookRepository.GetAsync(input.Id);

            if (input.TotalBooks < 0)
                throw new UserFriendlyException("Số lượng không được âm!");

            book.TotalBooks = input.TotalBooks;
            await _bookRepository.UpdateAsync(book);
        }

        // Xóa sách -> Xóa BookCategory liên quan 
        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            // Xóa BookCategory
            var bookCategories = await _bookCategoryRepository
                .GetAllListAsync(bc => bc.BookId == id);
            foreach (var bc in bookCategories)
                await _bookCategoryRepository.DeleteAsync(bc);
            await _bookRepository.DeleteAsync(id);
        }

        // Gỡ ảnh bìa
        [AbpAuthorize]
        public async Task RemoveCoverAsync(int id)
        {
            var book = await _bookRepository.GetAsync(id);
            book.CoverImage = null;
            await _bookRepository.UpdateAsync(book);
        }

    }
}