using GYMManagmentSystem.Context;
using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMManagmentSystem.Repositories
{
    public class MembershipsRepository : IMembershipRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MembershipsRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<bool> AnyAsync(
            Expression<Func<Membership, bool>> predicate,
            CancellationToken ct)
        {
            return await _gymDbContext.Memberships
                .AnyAsync(predicate, ct);
        }

        public async Task<List<Membership>> GetAllAsync(
            CancellationToken ct)
        {
            return await _gymDbContext.Memberships
                .AsNoTracking()
                .ToListAsync(ct);
        }
    }
}