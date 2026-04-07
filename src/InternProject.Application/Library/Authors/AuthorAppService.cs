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
        public AuthorAppService(
            IRepository<Author, int> authorRepository,
            IRepository<Book, int> bookRepository,
            IRepository<BookCategory, int> bookCategoryRepository

            )
        {
            _authorRepository = authorRepository;
            _bookRepository = bookRepository;
            _bookCategoryRepository = bookCategoryRepository;

        }
        [AbpAuthorize("Pages.Authors.View")]
        public async Task<AuthorDto> GetAsync(EntityDto<int> input)
        {
            return await _authorRepository.GetAll()
                .Where(p =>  p.Id == input.Id)
                .Select(p => new AuthorDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description
                }).FirstOrDefaultAsync();
        }

        [AbpAuthorize("Pages.Authors.View")]
        public async Task<PagedResultDto<AuthorDto>> GetListAsync(AuthorInput input)
        {
            var query =
                from a in _authorRepository.GetAll()
                join b in _bookRepository.GetAll()
                    on a.Id equals b.AuthorId into books
                select new AuthorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    BookCount = books.Count()
                };

            if (!string.IsNullOrWhiteSpace(input.Search))
            {
                var keyword = input.Search.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(keyword));
            }

            var totalCount = await query.CountAsync();

            var authors = await query
                .OrderByDescending(x => x.Name) 
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<AuthorDto>(totalCount, authors);
        }

        [AbpAuthorize("Pages.Authors.Create")]
        public async Task CreateAsync(AuthorCreateInput input)
        {
            Author author = new Author()
            {
                Name = input.Name,
                Description = input.Description,
            };
            await _authorRepository.InsertAsync(author);

        }

        [AbpAuthorize("Pages.Authors.Edit")]
        public async Task UpdateAsync(AuthorUpdateInput input)
        {
            var author = await _authorRepository.GetAsync(input.Id);
            author.Name = input.Name;
            author.Description = input.Description;
            await _authorRepository.UpdateAsync(author);
        }

        [AbpAuthorize("Pages.Authors.Delete")]
        public async Task DeleteAsync(int id)
        {
            var bookIds = await _bookRepository.GetAll()
                .Where(b => b.AuthorId == id)
                .Select(b => b.Id)
                .ToListAsync();

            await _bookCategoryRepository.DeleteAsync(bc => bookIds.Contains(bc.BookId));

            await _bookRepository.DeleteAsync(b => b.AuthorId == id);

            await _authorRepository.DeleteAsync(id);
        }
    }
}