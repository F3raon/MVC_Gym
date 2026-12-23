using GymManagementG04.Repositories.Classes;
using Microsoft.EntityFrameworkCore;
using MVC_Gym.Contexts;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Interfaces;

namespace MVC_Gym.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                .Include(S => S.Trainer)
                .OrderByDescending(S => S.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking()
                .Include(S => S.Trainer)
                .FirstOrDefaultAsync(S => S.Id == id, ct);
        }
    }
}
