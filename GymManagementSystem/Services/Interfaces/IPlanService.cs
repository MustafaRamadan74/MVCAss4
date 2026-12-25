using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken = default);
        Task<(UpdatePlanViewModel? Model, string? ErrorMessage)> GetPlanForUpdateAsync(int id, CancellationToken cancellationToken = default);
        Task<(bool Success, string Message)> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default);
        Task<(bool Success, string Message)> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}
