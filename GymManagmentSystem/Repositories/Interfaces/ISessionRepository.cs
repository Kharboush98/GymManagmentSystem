using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<Session?> GetSessionAsync(int id, CancellationToken ct = default);

    }
}
