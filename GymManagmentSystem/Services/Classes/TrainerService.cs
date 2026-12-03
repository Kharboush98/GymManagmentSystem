using AutoMapper;
using AutoMapper.Execution;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;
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
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;

            var isPhoneExists = await _trainerRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExists)
                return false;

            var isEmailExist = await _trainerRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExist)
                return false;

            var member = _mapper.Map<Trainer>(model);
            var res = await _trainerRepo.AddAsync(member, ct);

            return res > 0;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, false, ct);
            if (trainer is null)
                return null;

            return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
        }


        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id,false, ct);
            if (trainer is null)
                return false;
            
            var session = await _trainerRepo.TrainerHasSessionsAsync(id, ct);
            if (session)
                return false;


            return await _trainerRepo.DeleteAsync(trainer, ct) > 0;

        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, false, ct);

            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, true, ct);

            if (trainer is null)
                return false;

            var isPhoneExists = await _trainerRepo.AnyAsync(T => T.Phone == model.Phone && T.Id != id, ct);
            if (isPhoneExists)
                return false;

            var isEmailExist = await _trainerRepo.AnyAsync(T => T.Email == model.Email && T.Id != id, ct);
            if (isEmailExist)
                return false;

            _mapper.Map<UpdateTrainerViewModel, Trainer>(model, trainer);
            var res = await _trainerRepo.UpdateAsync(ct);

            return res > 0;
        }
    }
}
