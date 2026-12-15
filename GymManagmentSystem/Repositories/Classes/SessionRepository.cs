using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions.AsNoTracking()
                                            .Include(s => s.Trainer);

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.ToListAsync(ct);
        }

        public async Task<Session?> GetSessionAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                                            .Include(s => s.Trainer)  
                                            .FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}
