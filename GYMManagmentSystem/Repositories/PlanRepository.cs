using GYMManagmentSystem.Context;
using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using Microsoft.EntityFrameworkCore;

namespace GYMManagmentSystem.Repositries
{
    public class PlanRepositery : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        //private GymDbContext dbContext = new GymDbContext();
        public PlanRepositery(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<IEnumerable<Plan>> GetPlansAsync(
            CancellationToken ct = default)
        {
            var plans = await _dbContext.Plans
                .AsNoTracking()
                .ToListAsync(ct);

            return plans;
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {

           return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}