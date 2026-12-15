using GymManagementG04.Repositories.Classes;
using Microsoft.EntityFrameworkCore;
using MVC_Gym.Contexts;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepositories
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking()
                .Include(M => M.Member)
                .Include(M => M.Plan);

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.OrderBy(M => M.StartDate).ToListAsync(ct);
        }

        public async Task<IEnumerable<Membership>> GetAllActiveOrUpcomingAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                .Include(M => M.Member)
                .Include(M => M.Plan)
                .Where(M => M.EndDate > DateTime.Now)
                .OrderBy(M => M.StartDate)
                .ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                .Where(M => M.MemberId == memberId && M.EndDate > dateTime)
                .Select(M => M.EndDate)
                .MaxAsync(endDate => (DateTime?)endDate, ct);
        }
    }
}