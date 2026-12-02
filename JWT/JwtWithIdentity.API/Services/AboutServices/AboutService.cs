using AutoMapper;
using JwtWithIdentity.API.DTOs.AboutDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Abouts;

namespace JwtWithIdentity.API.Services.AboutServices
{
    public class AboutService(IAboutRepository _repository, IMapper _mapper) : IAboutService
    {
        public async Task CreateAsync(CreateAboutDto dto)
        {
            var about = _mapper.Map<About>(dto);
            await _repository.CreateAsync(about);
        }

        public async Task DeleteAsync(int id)
        {
            var about = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(about);
        }

        public async Task<List<ResultAboutDto>> GetAllAsync()
        {
            var about = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultAboutDto>>(about);
        }

        public async Task<UpdateAboutDto> GetByIdAsync(int id)
        {
            var about = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateAboutDto>(about);
        }

        public async Task UpdateAsync(UpdateAboutDto dto)
        {
            var about = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, about);
            await _repository.UpdateAsync(about);
        }
    }
}
