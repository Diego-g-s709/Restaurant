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
            CreateMap<Reservatie, ReservatieViewModel>()
                .ForMember(dest => dest.MaxAantalPersonen, opt => opt.Ignore())
                .ForMember(dest => dest.BeschikbareTijdsloten, opt => opt.Ignore());

            CreateMap<ReservatieViewModel, Reservatie>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.KlantId, opt => opt.Ignore())
                .ForMember(dest => dest.Bestaald, opt => opt.Ignore())
                .ForMember(dest => dest.IsAanwezig, opt => opt.Ignore())
                .ForMember(dest => dest.EvaluatieAantalSterren, opt => opt.Ignore());

            CreateMap<Tijdslot, TijdslotListViewModel>()
                .ForMember(dest => dest.IsBeschikbaar, opt => opt.Ignore());

            CreateMap<CreateEmployeeViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Actief, opt => opt.MapFrom(src => true));

            CreateMap<CustomUser, EditMedewerkerViewModel>()
                .ForMember(dest => dest.RolId, opt => opt.Ignore());

            CreateMap<EditMedewerkerViewModel, CustomUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));
            CreateMap<Reservatie, ReservatieBevestigingViewModel>()
                .ForMember(dest => dest.ReservatieId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TijdslotNaam, opt => opt.Ignore());
        }
    }
}