using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository,
            IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        public async Task<(UpdatePlanViewModel? Model, string? ErrorMessage)> GetPlanForUpdateAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return (null, "Invalid plan ID.");

            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
                return (null, "This plan cannot be edited.");

            var hasCurrentMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now,
                cancellationToken);

            if (hasCurrentMembership)
                return (null, "This plan has active or upcoming memberships and cannot be edited.");

            var model = _mapper.Map<UpdatePlanViewModel>(plan);
            return (model, null);
        }

        public async Task<(bool Success, string Message)> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
                return (false, "This plan cannot be edited.");

            var hasCurrentMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now,
                cancellationToken);

            if (hasCurrentMembership)
                return (false, "This plan has active or upcoming memberships and cannot be edited.");

            _mapper.Map(model, plan);
            plan.UpdatedAt = DateTime.Now;

            var rows = await _planRepository.UpdateAsync(cancellationToken);
            return rows > 0
                ? (true, "Plan updated successfully.")
                : (false, "Failed to update plan.");
        }

        public async Task<(bool Success, string Message)> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null)
                return (false, "Plan not found.");

            // Block deactivating if active or upcoming memberships exist
            if (plan.IsActive)
            {
                var hasCurrentMembership = await _membershipRepository.AnyAsync(
                    m => m.PlanId == id && m.EndDate > DateTime.Now,
                    cancellationToken);

                if (hasCurrentMembership)
                    return (false, "Cannot deactivate a plan with active or upcoming memberships.");
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            var rows = await _planRepository.UpdateAsync(cancellationToken);
            if (rows == 0)
                return (false, "Failed to change plan status.");

            var statusLabel = plan.IsActive ? "activated" : "deactivated";
            return (true, $"Plan '{plan.Name}' has been {statusLabel}.");
        }
    }
}
