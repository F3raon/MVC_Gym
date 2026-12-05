using MVC_Gym.Entities;

namespace GymManagementG04.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
    }
}