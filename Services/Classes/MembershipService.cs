using AutoMapper;
using MVC_Gym.Repositories.Interfaces;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Memberships;

namespace MVC_Gym.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepositories _membershipRepo;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepositories membershipRepo, IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
