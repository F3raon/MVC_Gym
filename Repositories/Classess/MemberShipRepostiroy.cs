using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Classess
{
    public class MemberShipRepostiroy : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberShipRepostiroy( GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
