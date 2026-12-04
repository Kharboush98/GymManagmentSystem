using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetMembershipsWithMemberAndPlanAsync(Expression<Func<Membership , bool>> predicate = null , CancellationToken ct = default);
    }
}
