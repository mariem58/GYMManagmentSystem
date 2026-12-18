using GYMManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GYMManagmentSystem.Repoditeris.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct=default);
        Task<int> AddAsync(Member member,CancellationToken ct=default);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate,bool traking=false,CancellationToken ct=default);
        Task<int> UpdateMemberAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Member member, CancellationToken ct = default);


    }


}
