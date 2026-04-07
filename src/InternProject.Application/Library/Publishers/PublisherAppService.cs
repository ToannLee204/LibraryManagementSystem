using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using InternProject.Library.Publishers.Dto;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace InternProject.Library.Publishers
{
    public class PublisherAppService : ApplicationService, IPublisherAppService
    {
        private readonly IRepository<Publisher, int> _publisherRepository;
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<BookCategory, int> _bookCategoryRepository;
        public PublisherAppService(
           IRepository<Publisher, int> publisherRepository, 
           IRepository<Book, int> bookRepository , 
           IRepository<BookCategory ,int> bookCategoryRepository
        )
        {
            _publisherRepository = publisherRepository;
            _bookRepository = bookRepository;
            _bookCategoryRepository = bookCategoryRepository;
        }
        [AbpAuthorize("Pages.Publishers.View")]
        public async Task<PublisherDto> GetAsync(EntityDto<int> input)
        {
            return await _publisherRepository.GetAll()
                .Where(p => p.Id == input.Id)
                .Select(p => new PublisherDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PhoneNumber = p.PhoneNumber,
                    Address = p.Address
                }).FirstOrDefaultAsync();
              
        }
        [AbpAuthorize("Pages.Publishers.View")]
        public async Task<PagedResultDto<PublisherDto>> GetListAsync(PublisherInput input)
        {
            var query =
                from p in _publisherRepository.GetAll()
                join b in _bookRepository.GetAll()
                    on p.Id equals b.PublisherId into books
                select new PublisherDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PhoneNumber = p.PhoneNumber,
                    Address = p.Address,
                    BookCount = books.Count()
                };

            query = query
                .WhereIf(!string.IsNullOrWhiteSpace(input.Search),
                    p => p.Name.Contains(input.Search));

            var totalCount = await query.CountAsync();

            var publishers = await query
                .OrderByDescending(p => p.Name) 
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<PublisherDto>(totalCount, publishers);
        }

        [AbpAuthorize("Pages.Publishers.Create")]
        public async Task CreateAsync(PublisherCreateInput input)
        {
            Publisher publisher = new Publisher()
            {
                Name = input.Name,
                PhoneNumber = input.PhoneNumber,
                Address = input.Address,
            };

            await _publisherRepository.InsertAsync(publisher);
        }
        [AbpAuthorize("Pages.Publishers.Edit")]
        public async Task UpdateAsync(PublisherUpdateInput input)
        {
            var publisher = await _publisherRepository.GetAsync(input.Id);
            publisher.Name = input.Name;
            publisher.PhoneNumber = input.PhoneNumber;
            publisher.Address = input.Address;
            await _publisherRepository.UpdateAsync(publisher);
        }
        [AbpAuthorize("Pages.Publishers.Delete")]
        public async Task DeleteAsync(int id)
        {
            var bookIds = await _bookRepository.GetAll()
                .Where(b => b.PublisherId == id)
                .Select(b => b.Id)
                .ToListAsync();

            await _bookCategoryRepository.DeleteAsync(bc => bookIds.Contains(bc.BookId));

            await _bookRepository.DeleteAsync(b => b.PublisherId == id);

            await _publisherRepository.DeleteAsync(id);
        }
    }
}