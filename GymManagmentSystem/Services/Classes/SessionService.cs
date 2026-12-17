using AutoMapper;
using AutoMapper.Execution;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Memberships;
using GymManagmentSystem.ViewModels.Sessions;

namespace GymManagmentSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepo, ITrainerRepository trainerRepo, IMapper mapper)
        {
            _sessionRepo = sessionRepo;
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.StartDate <= DateTime.Now.Date || model.EndDate <= model.StartDate)
                return false;

            if (model.Capacity < 1 || model.Capacity > 25)
                return false;

            var trainer = await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!trainer)
                return false;

            var session = _mapper.Map<Session>(model);

            return await _sessionRepo.AddAsync(session , ct) > 0;
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainer);
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllSessionsWithTrainerAsync(ct: ct);

            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionAsync(id, ct);
            if (session is null)
                return null;

            return _mapper.Map<SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, false, ct);
            return session is null ? null : _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, true, ct);


            if (model.StartDate <= DateTime.Now.Date || model.EndDate <= model.StartDate)
                return false;

            var trainer = await _trainerRepo.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!trainer)
                return false;

            _mapper.Map<UpdateSessionViewModel, Session>(model , session);
            var res = await _sessionRepo.UpdateAsync(ct);

            return res > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, false, ct);

            if (session is null)
                return false;

            var now = DateTime.Now;
            bool isOngoing = now >= session.StartDate && now <= session.EndDate;
            if (isOngoing)
                return false;

            var res = await _sessionRepo.DeleteAsync(session, ct) > 0;
            return res;
        }
    }
}
