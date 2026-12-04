using GYMManagmentSystem.Context;
using GYMManagmentSystem.Repoditeris.Contract;
using Microsoft.EntityFrameworkCore;

namespace GYMManagmentSystem.Repositries
{
    public class PlanRepositery:IPlanRepository
    {
        private GymDbContext dbContext=new GymDbContext();

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            var plans=await dbContext.Plans.AsNoTracking(ct);
            return plans;
        }
    }
}
