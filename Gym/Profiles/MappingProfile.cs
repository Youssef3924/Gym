using AutoMapper;
using Gym.Entities;
using Gym.ViewModels.MemberViewModels;
using Gym.ViewModels.PlanViewModels;

namespace Gym.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Member,MemberViewModel>();
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.Country} - {src.Address.City} - {src.Address.BuildingNumber}"))
                .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ?
                src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                 .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ?
                src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                 .ForMember(dest => dest.MembershipStatus,
                 opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ?
                 src.MemberSubscriptions.First().Status : null))
                 .ForMember(dest => dest.PlanName,
                 opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ?
                 src.MemberSubscriptions.First().Plan.Name : null));
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap< UpdatePlanViewModel,Plan>()
                .ForMember(dest=>dest.Name,opt=>opt.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Country = src.Country,
                }));
            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest
                    .Address.Country = src.Country;
                });

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Country,
                opt => opt.MapFrom(src => src.Address.Country))
                .ForMember(dest => dest.BuildingNumber,
                opt => opt.MapFrom(src => src.Address.BuildingNumber));
                
            
        }
    }
}
