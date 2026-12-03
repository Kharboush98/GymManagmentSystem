using GymManagmentSystem.ViewModels.Trainer;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface ITrainerService 
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

    }
}
