using AutoMapper;
using JwtWithIdentity.API.DTOs.ContactDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Helpers;
using JwtWithIdentity.API.Repositories.Contacts;
using JwtWithIdentity.API.Services.MailServices;

namespace JwtWithIdentity.API.Services.ContactServices
{
    public class ContactService(IContactRepository _repository, IMapper _mapper, IMailService _service) : IContactService
    {
        public async Task CreateAsync(CreateContactDto dto)
        {
            var contact = _mapper.Map<Contact>(dto);
            contact.CreatedDate = DateTime.Now;
            await _repository.CreateAsync(contact);
            var body = EmailTemplates.ContactReceived(contact.Name, contact.Subject);
            await _service.SendEmailAsync(contact.Email, "KOPPEE - Mesajınız Bize Ulaştı", body);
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

        public async Task ReplyAsync(ReplyContactDto dto)
        {
            var contact = await _repository.GetByIdAsync(dto.Id);
            if (contact is null) return;

            contact.AdminReply = dto.AdminReply;
            contact.IsReplied = true;
            await _repository.UpdateAsync(contact);

            var body = EmailTemplates.ContactReply(contact.Name, contact.Subject, dto.AdminReply);
            await _service.SendEmailAsync(contact.Email, $"KOPPEE - Mesajınıza Yanıt Var: {contact.Subject}", body);
        }

        public async Task UpdateAsync(UpdateContactDto dto)
        {
            var contact = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, contact);
            await _repository.UpdateAsync(contact);
        }
    }
}
