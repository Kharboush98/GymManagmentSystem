using GymManagmentSystem.ViewModels.Sessions;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
    }
}
