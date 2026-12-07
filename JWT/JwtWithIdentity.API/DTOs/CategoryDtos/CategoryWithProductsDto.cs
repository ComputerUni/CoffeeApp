using JwtWithIdentity.API.DTOs.ProductDtos;

namespace JwtWithIdentity.API.DTOs.CategoryDtos
{
    public class CategoryWithProductsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ResultProductDto> Products { get; set; }
    }
}
