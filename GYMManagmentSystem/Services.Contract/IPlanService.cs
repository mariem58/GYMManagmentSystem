using GYMManagmentSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace GYMManagmentSystem.Services.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync( CancellationToken ct=default);
        Task<UpdatePlanViewModel?> getPlanToUpdateAsync(int id,CancellationToken ct=default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlan, CancellationToken ct=default);

        Task<bool> ToggleActivationAsync(int id,CancellationToken ct=default);
      
    }
}
