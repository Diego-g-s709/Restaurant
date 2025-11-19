namespace Restaurant.Configuration
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- GEBRUIKERS ---

            CreateMap<RegisterViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Actief, opt => opt.MapFrom(src => true));

            CreateMap<CreateEmployeeViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Actief, opt => opt.MapFrom(src => true));

            CreateMap<CustomUser, EditMedewerkerViewModel>()
                .ForMember(dest => dest.RolId, opt => opt.Ignore());

            CreateMap<EditMedewerkerViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));
        }
    }
}