using AutoMapper;
using JwtWithIdentity.API.DTOs.TestimonialDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Testimonials;

namespace JwtWithIdentity.API.Services.TestimonialServices
{
    public class TestimonialService(ITestimonialRepository _repository, IMapper _mapper) : ITestimonialService
    {
        public async Task CreateAsync(CreateTestimonialDto dto)
        {
            var testimonial = _mapper.Map<Testimonial>(dto);
            await _repository.CreateAsync(testimonial);
        }

        public async Task DeleteAsync(int id)
        {
            var testimonial = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(testimonial);
        }

        public async Task<List<ResultTestimonialDto>> GetAllAsync()
        {
            var testimonials = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultTestimonialDto>>(testimonials);
        }

        public async Task<UpdateTestimonialDto> GetByIdAsync(int id)
        {
            var testimonial = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateTestimonialDto>(testimonial);
        }

        public async Task UpdateAsync(UpdateTestimonialDto dto)
        {
            var testimonial = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, testimonial);
            await _repository.UpdateAsync(testimonial);
        }
    }
}
