
namespace MVC_Gym.Repositories.Interfaces
{
    public interface IPlanRepository
    {
            Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpateAsync(CancellationToken ct = default);
    }
}
