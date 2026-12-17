using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int id, CancellationToken ct = default);
    }
}
