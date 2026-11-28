using System.Linq.Expressions;

namespace MVC_Gym.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression <Func<Membership, bool>> predicate, CancellationToken ct ); 
    }
}
