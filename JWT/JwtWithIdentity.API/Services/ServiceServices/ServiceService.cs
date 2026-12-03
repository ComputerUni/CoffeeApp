using AutoMapper;
using JwtWithIdentity.API.DTOs.ServiceDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.Services;

namespace JwtWithIdentity.API.Services.ServiceServices
{
    public class ServiceService(IServiceRepository _repository, IMapper _mapper) : IServiceService
    {
        public async Task CreateAsync(CreateServiceDto dto)
        {
            var service = _mapper.Map<Service>(dto);
            await _repository.CreateAsync(service);
        }

        public async Task DeleteAsync(int id)
        {
            var service = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(service);
        }

        public async Task<List<ResultServiceDto>> GetAllAsync()
        {
            var services = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultServiceDto>>(services);
        }

        public async Task<UpdateServiceDto> GetByIdAsync(int id)
        {
            var service = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateServiceDto>(service);
        }

        public async Task UpdateAsync(UpdateServiceDto dto)
        {
            var service = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, service);
            await _repository.UpdateAsync(service);
        }
    }
}
