using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Repositries;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanRepository planRepository = new PlanRepositery();

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetPlansAsync(ct);

            return View(plans);
        }
    }
}