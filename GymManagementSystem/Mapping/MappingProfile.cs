using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Plan mappings
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // Member mappings
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src =>
                    src.Memberships
                       .OrderByDescending(m => m.EndDate)
                       .FirstOrDefault(m => m.EndDate > DateTime.Now)!.Plan.Name))
                .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom(src =>
                    src.Memberships
                       .OrderByDescending(m => m.EndDate)
                       .FirstOrDefault(m => m.EndDate > DateTime.Now)!.Status))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src =>
                    src.Memberships
                       .OrderByDescending(m => m.EndDate)
                       .FirstOrDefault(m => m.EndDate > DateTime.Now) != null
                        ? src.Memberships
                            .OrderByDescending(m => m.EndDate)
                            .First(m => m.EndDate > DateTime.Now).StartDate.ToShortDateString()
                        : null))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src =>
                    src.Memberships
                       .OrderByDescending(m => m.EndDate)
                       .FirstOrDefault(m => m.EndDate > DateTime.Now) != null
                        ? src.Memberships
                            .OrderByDescending(m => m.EndDate)
                            .First(m => m.EndDate > DateTime.Now).EndDate.ToShortDateString()
                        : null));

            // Trainer mappings
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(_ => DateTime.Now));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
                .ForMember(dest => dest.Gender, opt => opt.Ignore())
                .ForMember(dest => dest.HireDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
        }
    }
}
