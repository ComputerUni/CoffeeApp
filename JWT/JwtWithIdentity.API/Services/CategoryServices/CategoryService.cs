using AutoMapper;
using JwtWithIdentity.API.DTOs.CategoryDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Categories;

namespace JwtWithIdentity.API.Services.CategoryServices
{
    public class CategoryService(ICategoryRepository _repository, IMapper _mapper) : ICategoryService
    {
        public async Task CreateAsync(CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            await _repository.CreateAsync(category);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(category);
        }

        public async Task<List<ResultCategoryDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultCategoryDto>>(categories);
        }

        public async Task<List<CategoryWithProductsDto>> GetAllWithProductsAsync()
        {
            var categories = await _repository.GetCategoriesWithProductsAsync();
            return _mapper.Map<List<CategoryWithProductsDto>>(categories);
        }

        public async Task<UpdateCategoryDto> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateCategoryDto>(category);
        }

        public async Task UpdateAsync(UpdateCategoryDto dto)
        {
            var category = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, category);
            await _repository.UpdateAsync(category);

        }
    }
}
