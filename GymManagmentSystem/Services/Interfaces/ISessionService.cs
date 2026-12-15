using GymManagmentSystem.ViewModels.Members;
using GymManagmentSystem.ViewModels.Memberships;
using GymManagmentSystem.ViewModels.Sessions;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id , CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default);

    }
}
