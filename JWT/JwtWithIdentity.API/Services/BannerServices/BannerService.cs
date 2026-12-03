using AutoMapper;
using JwtWithIdentity.API.DTOs.BannerDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Banners;

namespace JwtWithIdentity.API.Services.BannerServices
{
    public class BannerService(IBannerRepository _repository, IMapper _mapper) : IBannerService
    {
        public async Task CreateAsync(CreateBannerDto dto)
        {
            var banner = _mapper.Map<Banner>(dto);
            await _repository.CreateAsync(banner);
        }

        public async Task DeleteAsync(int id)
        {
            var banner = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(banner);
        }

        public async Task<List<ResultBannerDto>> GetAllAsync()
        {
            var banners = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultBannerDto>>(banners);
        }

        public async Task<UpdateBannerDto> GetByIdAsync(int id)
        {
            var banner = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateBannerDto>(banner);
        }

        public async Task UpdateAsync(UpdateBannerDto dto)
        {
            var banner = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, banner);
            await _repository.UpdateAsync(banner);
        }
    }
}
