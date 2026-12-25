using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken cancellationToken = default);
    }
}
