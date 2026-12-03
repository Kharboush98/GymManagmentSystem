using AutoMapper;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Memberships;
using GymManagmentSystem.ViewModels.Trainer;

namespace GymManagmentSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepo , IMapper mapper)
        {
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }
    }
}
