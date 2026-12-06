using GymManagementG04.Repositories.Interfaces;
using MVC_Gym.Entities;
using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Interfaces
{
    public interface IMembershipRepositories : IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
    }
}
