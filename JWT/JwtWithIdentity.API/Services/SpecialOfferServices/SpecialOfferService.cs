using AutoMapper;
using JwtWithIdentity.API.DTOs.SpecialOfferDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.SpecialOffers;

namespace JwtWithIdentity.API.Services.SpecialOfferServices
{
    public class SpecialOfferService(ISpecialOfferRepository _repository, IMapper _mapper) : ISpecialOfferService
    {
        public async Task CreateAsync(CreateSpecialOfferDto dto)
        {
            var specialOffer = _mapper.Map<SpecialOffer>(dto);
            await _repository.CreateAsync(specialOffer);
        }

        public async Task DeleteAsync(int id)
        {
            var specialOffer = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(specialOffer);
        }

        public async Task<List<ResultSpecialOfferDto>> GetAllAsync()
        {
            var specialOffers = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultSpecialOfferDto>>(specialOffers);
        }

        public async Task<UpdateSpecialOfferDto> GetByIdAsync(int id)
        {
            var specialOffer = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateSpecialOfferDto>(specialOffer);
        }

        public async Task UpdateAsync(UpdateSpecialOfferDto dto)
        {
            var specialOffer = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, specialOffer);
            await _repository.UpdateAsync(specialOffer);
        }
    }
}
