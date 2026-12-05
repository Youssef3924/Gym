using static Gym.ViewModels.MemberViewModels.MemberViewModel;

namespace Gym.ViewModels.MemberViewModels
{
    public class MemberDetailsViewModel : MemberViewModel
        {
            public string DateOfBirth { get; set; } = default!;
            public string Address { get; set; } = default!;

            // Current (active or upcoming) membership, if any
            public string? PlanName { get; set; }
            public string? MembershipStatus { get; set; }
            public string? MembershipStartDate { get; set; }
            public string? MembershipEndDate { get; set; }
       }
    
}
