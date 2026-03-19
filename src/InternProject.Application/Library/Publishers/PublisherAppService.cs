using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using InternProject.Library.Categories.Dto;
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
        public PublisherAppService(
           IRepository<Publisher, int> publisherRepository, IRepository<Book, int> bookRepository
        )
        {
            _publisherRepository = publisherRepository;
            _bookRepository = bookRepository;
        }

        public async Task<PublisherDto> GetAsync(EntityDto<int> input)
        {
            var publisher = await _publisherRepository.GetAsync(input.Id);
            return new PublisherDto
            {
                Id = publisher.Id,
                Name = publisher.Name,
                PhoneNumber = publisher.PhoneNumber,
                Address = publisher.Address,
            };
        }

        public async Task<List<PublisherDto>> GetListAsync(PublisherInput input)
        {
            var publishers = await _publisherRepository.GetAllListAsync();
            var books = await _bookRepository.GetAllListAsync();

            if (!string.IsNullOrEmpty(input.Search))
            {
                publishers = publishers
                    .Where(a => a.Name.Contains(input.Search))
                    .ToList();
            }

            return publishers.Select(a => new PublisherDto
            {
                Id = a.Id,
                Name = a.Name,
                PhoneNumber = a.PhoneNumber,
                Address = a.Address,
                BookCount = books.Count(b => b.PublisherId == a.Id)
            }).ToList();
        }

        [AbpAuthorize]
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
        [AbpAuthorize]
        public async Task UpdateAsync(PublisherUpdateInput input)
        {
            var publisher = await _publisherRepository.GetAsync(input.Id);
            publisher.Name = input.Name;
            publisher.PhoneNumber = input.PhoneNumber;
            publisher.Address = input.Address;
            await _publisherRepository.UpdateAsync(publisher);
        }
        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            await _publisherRepository.DeleteAsync(id);
        }
    }
}