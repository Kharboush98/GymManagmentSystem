using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Policy;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking()
                                              .Include(M => M.Member)
                                              .Include(M => M.Plan);

            if(predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(M => M.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                                         .Where(M => M.MemberID == memberId && M.EndDate > dateTime)
                                         .Select(M => M.EndDate)
                                         .MaxAsync(endDate => (DateTime?)endDate, ct);
        }
    }
}
