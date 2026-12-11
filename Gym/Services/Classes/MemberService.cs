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
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository,IMapper Mapper, IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            mapper = Mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOld) return false;
            var emailExist=await _memberRepository.AnyAsync(e=>e.Email == model.Email,ct);
            var phoneExist=await _memberRepository.AnyAsync(p=>p.Phone == model.Phone,ct);

            if (emailExist || phoneExist) return false;

            var member = mapper.Map<CreateMemberViewModel, Member>(model);
            return await _memberRepository.AddAsync(member,ct)>0;
           
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepository.GetAllAsync(ct);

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

        public async  Task<UpdateMemberViewModel?> GetMemberDetailsByUpdateMemberViewModelAsync(int id, CancellationToken ct = default)
        {

            var member = await _memberRepository.GetByIdAsync(m => m.Id == id,ct);
            if( member is null) return null;
            var model =mapper.Map<Member, UpdateMemberViewModel>(member);
            return model;
        }

        public async Task<bool> UpdateMemberAsync(UpdateMemberViewModel model,int id, CancellationToken ct = default)
        {

            var EmailExist =await _memberRepository.AnyAsync(e=>e.Email== model.Email);
            var PhoneExist =await _memberRepository.AnyAsync(e=>e.Phone== model.Phone);
            if (EmailExist || PhoneExist) { return false; }

            var member = await _memberRepository.GetByIdAsync(m => m.Id == id, ct, true);
            if (member is null) return false;
            mapper.Map(model,member);
            member.UpdatedAt = DateTime.UtcNow;
            return await _memberRepository.UpdateAsync(ct)>0;
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default) {
            bool hasActiveMembership = await _membershipRepository.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now,ct);

            if(hasActiveMembership) return false;
             
            var member =await _memberRepository.GetByIdAsync(m=>m.Id == id, ct, true);
            if(member is null) return false;
            return await _memberRepository.RemoveAsync(member)>0;
        }
    }
}
