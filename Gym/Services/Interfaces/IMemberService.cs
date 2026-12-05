using Gym.ViewModels.MemberViewModels;

namespace Gym.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct=default);

        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id,CancellationToken ct=default);
    }
}
