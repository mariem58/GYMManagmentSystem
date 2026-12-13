using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Services.Contract;
using GYMManagmentSystem.ViewModels.PlanViewModels;

namespace GYMManagmentSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetPlansAsync(ct);
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.isActive

            });
            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> getPlanToUpdateAsync(int id, CancellationToken ct = default)
        {

            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.isActive)
            {
                return null;
            }
           
            //if (await hasCurrentActiveMembershipAsync(id,ct))
            //    return null;

            var viewModel = new UpdatePlanViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
            return viewModel;

        }

      

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id,ct);

            if (plan is null || !plan.isActive)
                return false;
           
            //if (await hasCurrentActiveMembershipAsync(id,ct))
            //    return false;


            plan.Price = updatePlan.Price;
            plan.Description = updatePlan.Description;
            plan.DurationDays = updatePlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            return result;

        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);// get data from DB by Reposotry
            if (plan is null || (!plan.isActive && await hasCurrentActiveMembershipAsync(planId,ct)))
                return false;
            plan.isActive = !plan.isActive;// اعكس لو هى active هتبقي deactive و العكس صحيح بيعكس القيمه القديمه اللى راجعه من ال DB

            plan.UpdatedAt= DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        private async Task<bool> hasCurrentActiveMembershipAsync(int id,CancellationToken ct)
        {
            var hasActiveMembersips = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            return hasActiveMembersips;
        }
    }
}
