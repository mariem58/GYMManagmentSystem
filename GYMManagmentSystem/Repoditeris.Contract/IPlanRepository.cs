using GYMManagmentSystem.Entities;

namespace GYMManagmentSystem.Repoditeris.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetPlansAsync(
            CancellationToken ct = default);
    }
}