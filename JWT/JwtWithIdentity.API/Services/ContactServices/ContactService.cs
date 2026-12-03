using AutoMapper;
using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Contacts;

namespace JwtWithIdentity.API.Services.ContactServices
{
    public class ContactService(IContactRepository _repository, IMapper _mapper) : IContactService
    {
        public async Task CreateAsync(CreateContactDto dto)
        {
            var contact = _mapper.Map<Contact>(dto);
            contact.CreatedDate = DateTime.Now;
            await _repository.CreateAsync(contact);
        }

        public async Task DeleteAsync(int id)
        {
            var contact = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(contact);
        }

        public async Task<List<ResultContactDto>> GetAllAsync()
        {
            var contacts = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultContactDto>>(contacts);
        }

        public async Task<UpdateContactDto> GetByIdAsync(int id)
        {
            var contact = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateContactDto>(contact);
        }

        public async Task UpdateAsync(UpdateContactDto dto)
        {
            var contact = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, contact);
            await _repository.UpdateAsync(contact);
        }
    }
}
