using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Plans
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Plans.FindAsync(new object[] { id }, cancellationToken);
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
    }
}
