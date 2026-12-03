using AutoMapper;
using JwtWithIdentity.API.DTOs.SubscriberDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Subscribers;

namespace JwtWithIdentity.API.Services.SubscriberServices
{
    public class SubscriberService(ISubscriberRepository _repository, IMapper _mapper) : ISubscriberService
    {
        public async Task CreateAsync(CreateSubscriberDto dto)
        {
            var subscriber = _mapper.Map<Subscriber>(dto);
            await _repository.CreateAsync(subscriber);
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
