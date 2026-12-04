using GYMManagmentSystem.Context;
using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Repositries;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private PlanRepository planRepository = new PlanRepository();

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllAsync(ct);
            return View(plans);
        }
    }
}