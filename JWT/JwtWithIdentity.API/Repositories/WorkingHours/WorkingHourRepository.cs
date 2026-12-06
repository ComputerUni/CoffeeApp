using JwtWithIdentity.API.Context;
using JwtWithIdentity.API.Entities;
using JwtWithIdentity.API.Repositories.GenericRepositories;

namespace JwtWithIdentity.API.Repositories.WorkingHours
{
    public class WorkingHourRepository : GenericRepository<WorkingHour>, IWorkingHourRepository
    {
        public WorkingHourRepository(AppDbContext context) : base(context)
        {
        }
    }
}
