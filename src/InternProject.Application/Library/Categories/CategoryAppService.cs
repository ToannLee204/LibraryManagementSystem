using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Repositories;
using InternProject.Library.Authors.Dto;
using InternProject.Library.Categories.Dto;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Threading.Tasks;

namespace InternProject.Library.Categories
{
    public class CategoryAppService : ApplicationService, ICategoryAppService
    {
        private readonly IRepository<Category, int> _categoryRepository;
        private readonly IRepository<BookCategory, int> _bookCategoryRepository;

        public CategoryAppService(
            IRepository<Category, int> categoryRepository, 
            IRepository<BookCategory, int> bookCategoryRepository
            )
        {
            _categoryRepository = categoryRepository;
            _bookCategoryRepository = bookCategoryRepository;
        }
        [AbpAuthorize("Pages.Categories.View")]
        public async Task<CategoryDto> GetAsync(EntityDto<int> input)
        {
            return await _categoryRepository.GetAll()
                .Where( x => x.Id == input.Id )
                .Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).FirstOrDefaultAsync();
        }
        [AbpAuthorize("Pages.Categories.View")]
        public async Task<PagedResultDto<CategoryDto>> GetListAsync(CategoryInput input)
        {
            var query =
                from c in _categoryRepository.GetAll()
                join bc in _bookCategoryRepository.GetAll()
                    on c.Id equals bc.CategoryId into books
                select new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    BookCount = books.Count()
                };

            // Lọc (Search)
            if (!string.IsNullOrWhiteSpace(input.Search))
            {
                var keyword = input.Search.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(keyword));
            }

            var totalCount = await query.CountAsync();

            // Xử lý Sorting Động (Nếu Frontend không truyền gì thì mặc định xếp theo Name A-Z)
            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? "Name Asc" : input.Sorting;

            var categories = await query
                .OrderBy(sorting) // <-- Dynamic LINQ thay cho việc fix cứng
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<CategoryDto>(totalCount, categories);
        }

        [AbpAuthorize("Pages.Categories.Create")]
        public async Task CreateAsync(CategoryCreateInput input)
        {
            Category category = new Category()
            {
                Name = input.Name,
                Description = input.Description
            };
            await _categoryRepository.InsertAsync(category);

        }

        [AbpAuthorize("Pages.Categories.Edit")]
        public async Task UpdateAsync(CategoryUpdateInput input)
        {
            var category = await _categoryRepository.GetAsync(input.Id);
            category.Name = input.Name;
            category.Description = input.Description;
            await _categoryRepository.UpdateAsync(category);
        }

        [AbpAuthorize("Pages.Categories.Delete")]
        public async Task DeleteAsync(int id)
        {
            await _bookCategoryRepository.DeleteAsync(bc => bc.CategoryId == id);

            await _categoryRepository.DeleteAsync(id);
        }
    }
}