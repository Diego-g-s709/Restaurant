namespace Restaurant.Configuration
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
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

            CreateMap<Reservatie, ReservatieBevestigingViewModel>()
                .ForMember(dest => dest.ReservatieId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TijdslotNaam, opt => opt.Ignore());
        }
    }
}