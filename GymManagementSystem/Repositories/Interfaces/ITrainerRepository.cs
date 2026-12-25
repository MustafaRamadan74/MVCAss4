using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken cancellationToken = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken cancellationToken = default);
        Task<int> UpdateAsync(CancellationToken cancellationToken = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken cancellationToken = default);
    }
}
