using GymManagmentSystem.ViewModels.Memberships;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
