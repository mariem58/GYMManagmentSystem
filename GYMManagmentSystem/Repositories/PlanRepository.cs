using GYMManagmentSystem.Context;
using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using Microsoft.EntityFrameworkCore;

namespace GYMManagmentSystem.Repositries
{
    public class PlanRepositery : IPlanRepository
    {
        private GymDbContext dbContext = new GymDbContext();

        public async Task<IEnumerable<Plan>> GetPlansAsync(
            CancellationToken ct = default)
        {
            var plans = await dbContext.Plans
                .AsNoTracking()
                .ToListAsync(ct);

            return plans;
        }
    }
}