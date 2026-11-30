using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>>GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        // Member and Membership
        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(M => M.Memberships
                                                          .Where(Mb => Mb.EndDate > DateTime.Now)
                                                          .OrderBy(Mb => Mb.StartDate)
                                                          .Take(1))
                                           .ThenInclude(Mb => Mb.Plan)
                                           .FirstOrDefaultAsync(M => M.Id == id , ct);
        }
    }
}
