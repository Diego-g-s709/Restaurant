namespace Restaurant.Configuration
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- MAILS ---
            CreateMap<Mail, MailViewModel>().ReverseMap();
            CreateMap<Mail, SendMailViewModel>();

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

            CreateMap<Reservatie, MijnReservatiesViewModel>()
               .ForMember(dest => dest.ReservatieId, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.Datum, opt => opt.MapFrom(src => src.Datum.Value))
               .ForMember(dest => dest.TijdslotNaam, opt => opt.MapFrom(src => src.Tijdslot != null ? src.Tijdslot.Naam : "Onbekend"))
               .ForMember(dest => dest.AantalPersonen, opt => opt.MapFrom(src => src.AantalPersonen))
               .ForMember(dest => dest.Opmerking, opt => opt.MapFrom(src => src.Opmerking))
               .ForMember(dest => dest.Bestaald, opt => opt.MapFrom(src => src.Bestaald))
               .ForMember(dest => dest.IsAanwezig, opt => opt.MapFrom(src => src.IsAanwezig));

            // --- PRODUCT ---

            CreateMap<Product, ProductMenuViewModel>()
                .ForMember(dest => dest.CategorieNaam, opt => opt.MapFrom(src => src.Categorie.Naam))
                .ForMember(dest => dest.TypeNaam, opt => opt.MapFrom(src => src.Categorie.Type.Naam))
                .ForMember(dest => dest.Prijs, opt => opt.MapFrom(src => src.PrijsProducten.Where(pp => pp.DatumVanaf <= DateTime.Now)
                    .OrderByDescending(pp => pp.DatumVanaf)
                    .Select(pp => (decimal?)pp.Prijs)
                    .FirstOrDefault()));
        }
    }
}