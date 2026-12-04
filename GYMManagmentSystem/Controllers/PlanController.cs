using GYMManagmentSystem.Context;
using GYMManagmentSystem.Repoditeris.Contract;

<<<<<<< HEAD
using GYMManagmentSystem.Repositries;
=======
>>>>>>> 5737878b76d2c842ae4e806bddf934a8d689144a
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYMManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
<<<<<<< HEAD
        //private GymDbContext dbcontext = new GymDbContext();//DI will solve thisgit status
        private IPlanRepository planRepository=new PlanRepository();
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllAsync(ct);
=======
            }
       
    }
}
