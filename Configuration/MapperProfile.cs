

namespace Restaurant.Configuration
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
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
