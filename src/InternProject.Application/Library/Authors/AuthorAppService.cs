using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions; 
using InternProject.Library.Authors.Dto;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace InternProject.Library.Authors
{
    public class AuthorAppService : ApplicationService,IAuthorAppService
    {
        private readonly IRepository<Author, int> _authorRepository;
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<BookCategory, int> _bookCategoryRepository;
        private readonly IRepository<BookReservation, int> _bookReservationRepository;
        public AuthorAppService(
            IRepository<Author, int> authorRepository,
            IRepository<Book, int> bookRepository,
            IRepository<BookCategory, int> bookCategoryRepository,
            IRepository<BookReservation, int> bookReservationRepository
            )
        {
            _authorRepository = authorRepository;
            _bookRepository = bookRepository;
            _bookCategoryRepository = bookCategoryRepository;
            _bookReservationRepository = bookReservationRepository;
        }
        public async Task<AuthorDto> GetAsync(EntityDto<int> input)
        {
            var author = await _authorRepository.GetAsync(input.Id);

            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Description = author.Description
            };
        }


        public async Task<List<AuthorDto>> GetListAsync(AuthorInput input)
        {
            var authors = await _authorRepository.GetAllListAsync();
            var books = await _bookRepository.GetAllListAsync();
            if (!string.IsNullOrEmpty(input.Search))
            {
                var searchNormalized = RemoveDiacritics(input.Search.ToLower());

                authors = authors
                    .Where(a => RemoveDiacritics(a.Name.ToLower()).Contains(searchNormalized))
                    .ToList();
            }

            return authors.Select(a => new AuthorDto
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                BookCount = books.Count(b => b.AuthorId == a.Id)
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
        public async Task CreateAsync(AuthorCreateInput input)
        {
            Author author = new Author()
            {
                Name = input.Name,
                Description = input.Description,
            };
            await _authorRepository.InsertAsync(author);

        }

        [AbpAuthorize]
        public async Task UpdateAsync(AuthorUpdateInput input)
        {
            var author = await _authorRepository.GetAsync(input.Id);
            author.Name = input.Name;
            author.Description = input.Description;
            await _authorRepository.UpdateAsync(author);
        }

        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            // Lấy tất cả sách của tác giả
            var books = await _bookRepository.GetAllListAsync(b => b.AuthorId == id);

            foreach (var book in books)
            {
                // Xóa BookCategory liên quan
                var bookCategories = await _bookCategoryRepository
                    .GetAllListAsync(bc => bc.BookId == book.Id);
                foreach (var bc in bookCategories)
                    await _bookCategoryRepository.DeleteAsync(bc);

                // Xóa BookReservation liên quan
                var reservations = await _bookReservationRepository
                    .GetAllListAsync(r => r.BookId == book.Id);
                foreach (var r in reservations)
                    await _bookReservationRepository.DeleteAsync(r);

                // Xóa sách
                await _bookRepository.DeleteAsync(book);
            }

            // Xóa tác giả
            await _authorRepository.DeleteAsync(id);
        }
    }
}