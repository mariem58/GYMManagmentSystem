
using GYMManagmentSystem.Context;
using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using Microsoft.EntityFrameworkCore;

namespace GYMManagmentSystem.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(
            int id,
            DateTime now,
            CancellationToken ct = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .Include(m => m.Membersubscriptions
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
