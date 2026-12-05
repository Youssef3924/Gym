using AutoMapper;
using Gym.Entities;
using Gym.Repositories;
using Gym.Services.Interfaces;
using Gym.ViewModels.MemberViewModels;

namespace Gym.Services.Classes
{
    public class MemberService:IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper mapper;

        public MemberService(IMemberRepository memberRepository,IMapper Mapper)
        {
            _memberRepository = memberRepository;
            mapper = Mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepository.GetMembersAsync(ct);

            var MembersViewModel = mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(Members);
            return MembersViewModel;
  

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member=await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(id, ct);
            if(member is null) return null;
            var memberDetailsViewModel=mapper.Map<Member, MemberDetailsViewModel>(member);
         
            return memberDetailsViewModel;
        }
    }
}
