using AutoMapper;
using JwtWithIdentity.API.DTOs.SocialMediaDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.SocialMedias;

namespace JwtWithIdentity.API.Services.SocialMediaServices
{
    public class SocialMediaService(ISocialMediaRepository _repository, IMapper _mapper) : ISocialMediaService
    {
        public async Task CreateAsync(CreateSocialMediaDto dto)
        {
            var socialMedia = _mapper.Map<SocialMedia>(dto);
            await _repository.CreateAsync(socialMedia);
        }

        public async Task DeleteAsync(int id)
        {
            var socialMedia = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(socialMedia);
        }

        public async Task<List<ResultSocialMediaDto>> GetAllAsync()
        {
            var socialMedias = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultSocialMediaDto>>(socialMedias);
        }

        public async Task<UpdateSocialMediaDto> GetByIdAsync(int id)
        {
            var socialMedia = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateSocialMediaDto>(socialMedia);
        }

        public async Task UpdateAsync(UpdateSocialMediaDto dto)
        {
            var socialMedia = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, socialMedia);
            await _repository.UpdateAsync(socialMedia);
        }
    }
}
