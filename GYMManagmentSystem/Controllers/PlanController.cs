using GYMManagmentSystem.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYMManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext dbcontext = new GymDbContext();//DI will solve this

        public async Task<IActionResult> Index()
        {
            var plans = await dbcontext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
