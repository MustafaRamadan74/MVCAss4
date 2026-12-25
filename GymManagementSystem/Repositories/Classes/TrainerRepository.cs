using System.Linq.Expressions;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Trainers
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Trainers.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Trainers.AnyAsync(predicate, cancellationToken);
        }

        public async Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Sessions
                .AnyAsync(s => s.TrainerId == trainerId && s.StartDate > DateTime.Now, cancellationToken);
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken cancellationToken = default)
        {
            try
            {
                await _dbContext.Trainers.AddAsync(trainer, cancellationToken);
                return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> UpdateAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken cancellationToken = default)
        {
            try
            {
                _dbContext.Trainers.Remove(trainer);
                return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
