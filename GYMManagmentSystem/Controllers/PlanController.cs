using GYMManagmentSystem.Context;
using GYMManagmentSystem.Repositries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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