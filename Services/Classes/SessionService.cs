using AutoMapper;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Interfaces;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Sessions;

namespace MVC_Gym.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;

        public SessionService(
            ISessionRepository sessionRepo,
            ITrainerRepository trainerRepo,
            IMapper mapper)
        {
            _sessionRepo = sessionRepo;
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllSessionsWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerByIdAsync(id, ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
                return false;

            if (model.Capacity < 1 || model.Capacity > 25)
                return false;

            var trainerExists = await _trainerRepo.AnyAsync(T => T.Id == model.TrainerId, ct);
            if (!trainerExists)
                return false;

            var hasOverlap = await _sessionRepo.AnyAsync(
                S => S.TrainerId == model.TrainerId && S.StartDate < model.EndDate && S.EndDate > model.StartDate, ct);
            if (hasOverlap)
                return false;

            var session = _mapper.Map<Session>(model);
            return await _sessionRepo.AddAsync(session, ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, false, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return false;

            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
                return false;

            var trainerExists = await _trainerRepo.AnyAsync(T => T.Id == model.TrainerId, ct);
            if (!trainerExists)
                return false;

            var hasOverlap = await _sessionRepo.AnyAsync(
                S => S.Id != id && S.TrainerId == model.TrainerId && S.StartDate < model.EndDate && S.EndDate > model.StartDate, ct);
            if (hasOverlap)
                return false;

            _mapper.Map(model, session);
            return await _sessionRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null)
                return false;

            var now = DateTime.Now;
            var isOngoing = session.StartDate <= now && session.EndDate >= now;
            if (isOngoing)
                return false;

            return await _sessionRepo.DeleteAsync(session, ct) > 0;
        }
    }
}
