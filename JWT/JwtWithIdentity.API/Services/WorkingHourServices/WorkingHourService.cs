using AutoMapper;
using JwtWithIdentity.API.DTOs.WorkingHourDtos;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.WorkingHours;

namespace JwtWithIdentity.API.Services.WorkingHourServices
{
    public class WorkingHourService(IWorkingHourRepository _repository, IMapper _mapper) : IWorkingHourService
    {
        public async Task CreateAsync(CreateWorkingHourDto dto)
        {
            var workingHour = _mapper.Map<WorkingHour>(dto);
            await _repository.CreateAsync(workingHour);
        }

        public async Task DeleteAsync(int id)
        {
            var workingHour = await _repository.GetByIdAsync(id);
            await _repository.DeleteAsync(workingHour);
        }

        public async Task<List<ResultWorkingHourDto>> GetAllAsync()
        {
            var workingHours = await _repository.GetAllAsync();
            return _mapper.Map<List<ResultWorkingHourDto>>(workingHours);
        }

        public async Task<UpdateWorkingHourDto> GetByIdAsync(int id)
        {
            var workingHour = await _repository.GetByIdAsync(id);
            return _mapper.Map<UpdateWorkingHourDto>(workingHour);
        }

        public async Task UpdateAsync(UpdateWorkingHourDto dto)
        {
            var workingHour = await _repository.GetByIdAsync(dto.Id);
            _mapper.Map(dto, workingHour);
            await _repository.UpdateAsync(workingHour);
        }
    }
}
