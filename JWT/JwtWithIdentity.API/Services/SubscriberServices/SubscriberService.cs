using AutoMapper;
using JwtWithIdentity.API.DTOs.SubscriberDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Helpers;
using JwtWithIdentity.API.Repositories.Subscribers;
using JwtWithIdentity.API.Services.MailServices;

namespace JwtWithIdentity.API.Services.SubscriberServices
{
    public class SubscriberService(ISubscriberRepository _repository, IMapper _mapper, IMailService _service) : ISubscriberService
    {
        public async Task CreateAsync(CreateSubscriberDto dto)
        {
            var subscriber = _mapper.Map<Subscriber>(dto);
            subscriber.SubscribedDate = DateTime.Now;
            await _repository.CreateAsync(subscriber);

            if(subscriber.IsSpecialOffer)
            {
                var body = EmailTemplates.SpecialOfferJoined();
                await _service.SendEmailAsync(subscriber.Email, "KOPPEE - %50 Pazar Özel Teklifiniz Tanımlandı", body);
            }
            else
            {
                var body = EmailTemplates.NewsletterSubscribed();
                await _service.SendEmailAsync(subscriber.Email, "KOPPEE - Bülten Aboneliği Bilgilendirmesi", body);
            }
           
        }

        public async Task DeleteAsync(int id)
        {
            var subscriber = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(subscriber);
        }

        public async Task<List<ResultSubscriberDto>> GetAllAsync()
        {
            var subscribers = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultSubscriberDto>>(subscribers);
        }

        public async Task<ResultSubscriberDto> GetByIdAsync(int id)
        {
            var subscriber = await _repository.GetByIdAsync(id);
            return _mapper.Map<ResultSubscriberDto>(subscriber);
        }
    }
}
