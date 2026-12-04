using GYMManagmentSystem.Entities;
using GYMManagmentSystem.Repoditeris.Contract;

namespace GYMManagmentSystem.Repositories
{
    public class FakeRepository:IPlanRepository
    {

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            Console.WriteLine("Fake Test Cycle");
            var plans = new List<Plan>();
            return plans;
        }
    }
}
