using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using InternProject.Library.Authors.Dto;
using InternProject.Library.Categories.Dto;
using System.Collections.Generic;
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

        public async Task<CategoryDto> GetAsync(EntityDto<int> input)
        {
            var category= await _categoryRepository.GetAsync(input.Id);
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task<List<CategoryDto>> GetListAsync(CategoryInput input)
        {
            var categories = await _categoryRepository.GetAllListAsync();

            if (!string.IsNullOrEmpty(input.Search))
            {
                categories = categories
                    .Where(a => a.Name.Contains(input.Search))
                    .ToList();
            }

            var bookCategories = await _bookCategoryRepository.GetAllListAsync();

            return categories.Select(a => new CategoryDto
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                BookCount = bookCategories.Count(bc => bc.CategoryId == a.Id)
            }).ToList();
        }

        [AbpAuthorize]
        public async Task CreateAsync(CategoryCreateInput input)
        {
            Category category = new Category()
            {
                Name = input.Name,
                Description = input.Description
            };
            await _categoryRepository.InsertAsync(category);

        }

        [AbpAuthorize]
        public async Task UpdateAsync(CategoryUpdateInput input)
        {
            var category = await _categoryRepository.GetAsync(input.Id);
            category.Name = input.Name;
            category.Description = input.Description;
            await _categoryRepository.UpdateAsync(category);
        }

        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            // Xóa BookCategory liên quan
            var bookCategories = await _bookCategoryRepository
                .GetAllListAsync(bc => bc.CategoryId == id);
            foreach (var bc in bookCategories)
                await _bookCategoryRepository.DeleteAsync(bc);

            await _categoryRepository.DeleteAsync(id);
        }
    }
}