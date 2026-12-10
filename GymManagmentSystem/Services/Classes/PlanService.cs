using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Plans;

namespace GymManagmentSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepo;
        private readonly IMembershipRepository _membershipRepo;

        //dependecyInjection
        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            this._planRepo = planRepo;
            this._membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);

            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                isActive = p.isActive
            });

            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.isActive)
            {
                return null;
            }

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                return null;
            }

            var plansViewModel = new UpdatePlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

            return plansViewModel;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.isActive)
            {
                return false;
            }

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                return false;
            }

            //update
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Price = updatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

            var res = await _planRepo.UpdateAsync(ct);
            return res > 0;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if(plan is null)
                return false;

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships && plan.isActive)
            {
                return false;
            }

            plan.isActive = !plan.isActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepo.UpdateAsync(ct) > 0;

        }

    }
}
