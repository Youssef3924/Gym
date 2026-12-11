using Gym.Entities;
using Gym.ViewModels.MemberViewModels;

namespace Gym.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct=default);

        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id,CancellationToken ct=default);

        public Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);


        public Task<UpdateMemberViewModel?> GetMemberDetailsByUpdateMemberViewModelAsync(int id, CancellationToken ct = default);

        public Task<bool> UpdateMemberAsync(UpdateMemberViewModel model,int id,CancellationToken ct=default);
        public Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default);
    }
}
