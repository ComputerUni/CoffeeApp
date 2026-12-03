using JwtWithIdentity.API.DTOs.SpecialOfferDtos;
using JwtWithIdentity.API.DTOs.TestimonialDtos;

namespace JwtWithIdentity.API.Services.TestimonialServices
{
    public interface ITestimonialService
    {
        Task<List<ResultTestimonialDto>> GetAllAsync();
        Task<UpdateTestimonialDto> GetByIdAsync(int id);
        Task CreateAsync(CreateTestimonialDto dto);
        Task UpdateAsync(UpdateTestimonialDto dto);
        Task DeleteAsync(int id);
    }
}
