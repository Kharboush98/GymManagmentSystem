using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Session?> GetSessionAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                                            .Include(s => s.Trainer)  
                                            .FirstOrDefaultAsync(s => s.Id == id, ct);

        }
    }
}
