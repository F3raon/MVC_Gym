using GymManagementG04.Repositories.Interfaces;
using MVC_Gym.Entities;

namespace MVC_Gym.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct = default);
    }
}
