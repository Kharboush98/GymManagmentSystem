using GymManagmentSystem.ViewModels.Sessions;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id , CancellationToken ct = default);


    }
}
