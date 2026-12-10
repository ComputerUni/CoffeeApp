using JwtWithIdentity.API.DTOs.DashboardDtos;
using JwtWithIdentity.API.Entities;

namespace JwtWithIdentity.API.Services.DashboardServices
{
    public interface IDashboardService
    {
        Task<ResultDashboardDto> GetDashboardSummaryAsync();
    }
}
