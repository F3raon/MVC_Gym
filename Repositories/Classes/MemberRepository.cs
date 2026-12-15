using GymManagementG04.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MVC_Gym.Contexts;
using MVC_Gym.Entities;

namespace GymManagementG04.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                            .Include(M => M.Memberships
                                    .Where(Mb => Mb.EndDate > DateTime.Now)
                                    .OrderBy(Mb => Mb.CreatedAt)
                                    .Take(1))
                            .ThenInclude(Mb => Mb.Plan)
                            .FirstOrDefaultAsync(M => M.Id == id, ct);
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Where(M => M.Id == id)
                .Select(M => M.Photo)
                .FirstOrDefaultAsync(ct);
        }
    }
}