using GYMManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GYMManagmentSystem.Repoditeris.Contract
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(
            Expression<Func<Membership, bool>> predicate,
            CancellationToken ct);

        Task<List<Membership>> GetAllAsync(
            CancellationToken ct);
    }
}