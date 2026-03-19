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

        public AuthorAppService(IRepository<Author, int> authorRepository,IRepository<Book, int> bookRepository)
        {
            _authorRepository = authorRepository;
            _bookRepository = bookRepository;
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
            await _authorRepository.DeleteAsync(id);
        }
    }
}