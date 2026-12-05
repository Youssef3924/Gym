using AutoMapper;
using Gym.Entities;
using Gym.Repositories;
using Gym.Services.Interfaces;
using Gym.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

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

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOld) return false;
            var emailExist=await _memberRepository.AnyAsync(e=>e.Email == model.Email,ct);
            var phoneExist=await _memberRepository.AnyAsync(p=>p.Phone == model.Phone,ct);

            if (emailExist || phoneExist) return false;

            var member = mapper.Map<CreateMemberViewModel, Member>(model);
            return await _memberRepository.AddMemberAsync(member,ct)>0;
           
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

        pu
  
    }
}
