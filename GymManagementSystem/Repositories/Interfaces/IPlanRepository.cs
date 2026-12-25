using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> UpdateAsync(CancellationToken cancellationToken = default);
    }
}
