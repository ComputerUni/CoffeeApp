using AutoMapper;
using JwtWithIdentity.API.DTOs.OfferDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Offers;

namespace JwtWithIdentity.API.Services.OfferServices
{
    public class OfferService(IOfferRepository _repository, IMapper _mapper) : IOfferService
    {
        public async Task CreateAsync(CreateOfferDto dto)
        {
            var offer = _mapper.Map<Offer>(dto);
            await _repository.CreateAsync(offer);
        }

        public async Task DeleteAsync(int id)
        {
            var offer = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(offer);
        }

        public async Task<List<ResultOfferDto>> GetAllAsync()
        {
            var offers = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultOfferDto>>(offers);
        }

        public async Task<UpdateOfferDto> GetByIdAsync(int id)
        {
            var offer = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateOfferDto>(offer);
        }

        public async Task UpdateAsync(UpdateOfferDto dto)
        {
            var offer = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, offer);
            await _repository.UpdateAsync(offer);
        }
    }
}
