using AutoMapper;
using JwtWithIdentity.API.DTOs.ProductDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Products;

namespace JwtWithIdentity.API.Services.ProductServices
{
    public class ProductService(IProductRepository _repository, IMapper _mapper) : IProductService
    {
        public async Task CreateAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _repository.CreateAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(product);
        }

        public async Task<List<ResultProductDto>> GetAllAsync()
        {
            var products = await _repository.GetProductsWithCategoriesAsync();
            return _mapper.Map<List<ResultProductDto>>(products);
        }

        public async Task<UpdateProductDto> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateProductDto>(product);
        }

        public async Task UpdateAsync(UpdateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, product);
            await _repository.UpdateAsync(product);
        }
    }
}
