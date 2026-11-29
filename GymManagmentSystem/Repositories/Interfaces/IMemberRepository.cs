using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
    }
}
