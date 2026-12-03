using GymManagmentSystem.ViewModels.Trainer;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface ITrainerService 
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
    }
}
