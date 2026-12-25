using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .Include(m => m.Memberships)
                    .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }
    }
}
