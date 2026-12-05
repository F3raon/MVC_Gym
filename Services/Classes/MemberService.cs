using AutoMapper;
using GymManagementG04.Repositories.Interfaces;
using GymManagementG04.Services.Interfaces;
using GymManagementG04.ViewModels.Members;
using MVC_Gym.Entities;
using MVC_Gym.Repositories.Interfaces;
using MVC_Gym.ViewModels.Members;

namespace GymManagementG04.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMembershipRepositories _membershipRepo;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepo, IMembershipRepositories membershipRepo, IMapper mapper)
        {
            _memberRepo = memberRepo;
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;

            var isPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            var member = _mapper.Map<Member>(model);

            var result = await _memberRepo.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMembershipAsync(id, ct);
            if (member is null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<UpdateMemberViewmodel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, false, ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewmodel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewmodel model, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null)
                return false;

            var isPhoneExists = await _memberRepo.AnyAsync(M => M.Phone == model.Phone && M.Id != id, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _memberRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (isEmailExists)
                return false;

            _mapper.Map(model, member);
            var result = await _memberRepo.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null)
                return false;

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(Mb => Mb.MemberId == id && Mb.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberships)
                return false;

            return await _memberRepo.DeleteAsync(member, ct) > 0;
        }
    }
}