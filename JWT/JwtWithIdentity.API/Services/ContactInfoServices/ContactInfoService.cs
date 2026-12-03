using AutoMapper;
using JwtWithIdentity.API.DTOs.ContactInfoDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.ContactInfos;

namespace JwtWithIdentity.API.Services.ContactInfoServices
{
    public class ContactInfoService(IContactInfoRepository _repository, IMapper _mapper) : IContactInfoService
    {
        public async Task CreateAsync(CreateContactInfoDto dto)
        {
            var contactInfo = _mapper.Map<ContactInfo>(dto);
            await _repository.CreateAsync(contactInfo);
        }

        public async Task DeleteAsync(int id)
        {
            var contactInfo = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(contactInfo);
        }

        public async Task<List<ResultContactInfoDto>> GetAllAsync()
        {
            var contactInfos = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultContactInfoDto>>(contactInfos);
        }

        public async Task<UpdateContactInfoDto> GetByIdAsync(int id)
        {
            var contactInfo = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateContactInfoDto>(contactInfo);
        }

        public async Task UpdateAsync(UpdateContactInfoDto dto)
        {
            var contactInfo = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, contactInfo);
            await _repository.UpdateAsync(contactInfo);
        }
    }
}
