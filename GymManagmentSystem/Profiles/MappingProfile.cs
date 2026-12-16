using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Enums;
using GymManagmentSystem.ViewModels.Members;
using GymManagmentSystem.ViewModels.Memberships;
using GymManagmentSystem.ViewModels.Sessions;
using GymManagmentSystem.ViewModels.Trainer;
using Member = GymManagmentSystem.Entities.Member;

namespace GymManagmentSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShips();
            MapTrainer();
            MapSession();
        }

        private void MapMember()
        {
            CreateMap<Member , MemberViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.buildingNum}-{src.Address.street}-{src.Address.city}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Memberships.FirstOrDefault().Plan.Name))
                .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.Memberships.FirstOrDefault().Status))
                .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.Memberships.FirstOrDefault().StartDate.ToString()))
                .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.Memberships.FirstOrDefault().EndDate.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    buildingNum = src.BuildingNumber,
                    city = src.City,
                    street = src.Street,
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.buildingNum))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.city));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.buildingNum = src.BuildingNumber;
                    dest.Address.street = src.Street;
                    dest.Address.city = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapMemberShips()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.MemberName, options => options.MapFrom(src => src.Member.Name));

            CreateMap<Member, MemberSelectListViewModel>();

            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.buildingNum}-{src.Address.street}-{src.Address.city}"))
                .ForMember(dest => dest.Specialities, options => options.MapFrom(src => src.Specialities.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    buildingNum = src.BuildingNumber,
                    city = src.City,
                    street = src.Street,
                }))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => Enum.Parse<Gender>(src.Gender, true)))
                .ForMember(dest => dest.Specialities, opt => opt.MapFrom(src => Enum.Parse<Specialities>(src.Speciality, true)))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(_ => DateTime.Now));


            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.HireDate, options => options.MapFrom(src => src.HireDate.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.buildingNum}-{src.Address.street}-{src.Address.city}"));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.buildingNum))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.city))
                .ForMember(dest => dest.Speciality, options => options.MapFrom(src => src.Specialities.ToString()));

            CreateMap<UpdateTrainerViewModel , Trainer>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .ForMember(dest => dest.Specialities, opt => opt.MapFrom(src => Enum.Parse<Specialities>(src.Speciality, true)))
                .AfterMap((src, dest) =>
                {
                    dest.Address.buildingNum = src.BuildingNumber;
                    dest.Address.street = src.Street;
                    dest.Address.city = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, options => options.MapFrom(src => src.Trainer != null ? src.Trainer.Name : "Unassigned"))
                .ForMember(dest => dest.TimeRangeDisplay, opt => opt.MapFrom(src => $"{src.StartDate:hh:mm tt} - {src.EndDate:hh:mm tt}"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => 
                                                                   DateTime.Now < src.StartDate ? "Upcoming" :
                                                                   DateTime.Now > src.EndDate ? "Completed" : "ongoing"))
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.EndDate - src.StartDate));

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectListViewModel>();

            CreateMap<UpdateSessionViewModel, Session>().ReverseMap();

        }
    }
}
