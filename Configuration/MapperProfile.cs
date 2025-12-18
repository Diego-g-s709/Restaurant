namespace Restaurant.Configuration
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- MAILS ---
            CreateMap<Mail, MailViewModel>().ReverseMap();
            CreateMap<Mail, SendMailViewModel>();
            CreateMap<Review, ReviewViewModel>().ReverseMap();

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
                .ForMember(dest => dest.Bestaald, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.IsAanwezig, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.EvaluatieAantalSterren, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.WelkomstmailVerstuurdOp, opt => opt.Ignore())
                .ForMember(dest => dest.EvaluatieOpmerkingen, opt => opt.Ignore())
                .ForMember(dest => dest.CustomUser, opt => opt.Ignore())
                .ForMember(dest => dest.Tijdslot, opt => opt.Ignore())
                .ForMember(dest => dest.Tafellijsten, opt => opt.Ignore())
                .ForMember(dest => dest.Bestellingen, opt => opt.Ignore());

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

            // --- TAFELS ---
            CreateMap<Tafel, TafelSelectieViewModel>()
                .ForMember(dest => dest.Nummer, opt => opt.MapFrom(src => src.TafelNummer))
                .ForMember(dest => dest.Capaciteit, opt => opt.MapFrom(src => src.AantalPersonen))
                .ForMember(dest => dest.IsBeschikbaar, opt => opt.Ignore())
                .ForMember(dest => dest.TafelStatus, opt => opt.Ignore())
                .ForMember(dest => dest.IsGeselecteerd, opt => opt.Ignore())
                .ForMember(dest => dest.GereserveerdVoor, opt => opt.Ignore())
                .ForMember(dest => dest.StatusClass, opt => opt.Ignore())
                .ForMember(dest => dest.DisplayNaam, opt => opt.Ignore());

            // --- TAFELTOEWIJZING ---
            CreateMap<Reservatie, ReservatieTafelOverzichtViewModel>()
                .ForMember(dest => dest.KlantNaam, opt => opt.MapFrom(src =>
                    $"{src.CustomUser.Voornaam} {src.CustomUser.Achternaam}".Trim()))
                .ForMember(dest => dest.KlantEmail, opt => opt.MapFrom(src => src.CustomUser.Email ?? ""))
                .ForMember(dest => dest.KlantTelefoon, opt => opt.MapFrom(src => src.CustomUser.PhoneNumber ?? ""))
                .ForMember(dest => dest.TijdslotNaam, opt => opt.MapFrom(src => src.Tijdslot.Naam ?? ""))
                .ForMember(dest => dest.HeeftTafelToewijzing, opt => opt.MapFrom(src => src.Tafellijsten.Any()))
                .ForMember(dest => dest.AantalTafels, opt => opt.MapFrom(src => src.Tafellijsten.Count))
                .ForMember(dest => dest.TafelNummers, opt => opt.MapFrom(src =>
                    string.Join(", ", src.Tafellijsten.Select(tl => tl.Tafel.TafelNummer))))
                .ForMember(dest => dest.StatusBadge, opt => opt.MapFrom(src =>
                    src.IsAanwezig ? "Ingecheckt" :
                    src.Tafellijsten.Any() ? "Tafel toegewezen" : "Geen tafel"))
                .ForMember(dest => dest.StatusClass, opt => opt.MapFrom(src =>
                    src.IsAanwezig ? "badge bg-success" :
                    src.Tafellijsten.Any() ? "badge bg-info" : "badge bg-warning"));

            CreateMap<Reservatie, TafelToewijzenViewModel>()
                .ForMember(dest => dest.ReservatieId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.KlantNaam, opt => opt.MapFrom(src =>
                    $"{src.CustomUser.Voornaam} {src.CustomUser.Achternaam}".Trim()))
                .ForMember(dest => dest.KlantEmail, opt => opt.MapFrom(src => src.CustomUser.Email ?? ""))
                .ForMember(dest => dest.KlantTelefoon, opt => opt.MapFrom(src => src.CustomUser.PhoneNumber ?? ""))
                .ForMember(dest => dest.TijdslotNaam, opt => opt.MapFrom(src => src.Tijdslot.Naam ?? ""))
                .ForMember(dest => dest.HuidigeTafelNummers, opt => opt.MapFrom(src =>
                    src.Tafellijsten.Select(tl => tl.Tafel.TafelNummer).ToList()))
                .ForMember(dest => dest.BeschikbareTafels, opt => opt.Ignore())
                .ForMember(dest => dest.GeselecteerdeTafelIds, opt => opt.MapFrom(src =>
                    src.Tafellijsten.Select(tl => tl.TafelId).ToList()))
                .ForMember(dest => dest.TotaleCapaciteitGeselecteerd, opt => opt.Ignore());

            CreateMap<NieuweWalkInReservatieViewModel, Reservatie>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Datum, opt => opt.MapFrom(src => src.Datum))
                .ForMember(dest => dest.TijdSlotId, opt => opt.MapFrom(src => src.TijdslotId))
                .ForMember(dest => dest.AantalPersonen, opt => opt.MapFrom(src => src.AantalPersonen))
                .ForMember(dest => dest.Opmerking, opt => opt.MapFrom(src => src.Opmerking))
                .ForMember(dest => dest.KlantId, opt => opt.Ignore())
                .ForMember(dest => dest.Bestaald, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.IsAanwezig, opt => opt.MapFrom(src => true)) // Direct aanwezig
                .ForMember(dest => dest.EvaluatieAantalSterren, opt => opt.Ignore())
                .ForMember(dest => dest.WelkomstmailVerstuurdOp, opt => opt.Ignore())
                .ForMember(dest => dest.EvaluatieOpmerkingen, opt => opt.Ignore())
                .ForMember(dest => dest.CustomUser, opt => opt.Ignore())
                .ForMember(dest => dest.Tijdslot, opt => opt.Ignore())
                .ForMember(dest => dest.Tafellijsten, opt => opt.Ignore())
                .ForMember(dest => dest.Bestellingen, opt => opt.Ignore());

            CreateMap<Tafel, TafelViewModel>().ReverseMap();

            // inchecken

            CreateMap<Reservatie, ReservatieCheckInViewModel>()
                .ForMember(dest => dest.ReservatieId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.KlantNaam, opt => opt.MapFrom(src =>
                    $"{src.CustomUser.Voornaam} {src.CustomUser.Achternaam}".Trim()))
                .ForMember(dest => dest.TijdslotNaam, opt => opt.MapFrom(src => src.Tijdslot.Naam ?? ""))
                .ForMember(dest => dest.TafelNummers, opt => opt.MapFrom(src =>
                    string.Join(", ", src.Tafellijsten.Select(tl => tl.Tafel.TafelNummer))))
                .ForMember(dest => dest.HeeftTafelToewijzing, opt => opt.MapFrom(src => src.Tafellijsten.Any()))
                .ForMember(dest => dest.CheckInOpmerking, opt => opt.Ignore());

            // --- PRODUCT ---

            CreateMap<Product, ProductMenuViewModel>()
                .ForMember(dest => dest.CategorieNaam, opt => opt.MapFrom(src => src.Categorie.Naam))
                .ForMember(dest => dest.TypeNaam, opt => opt.MapFrom(src => src.Categorie.Type.Naam))
                .ForMember(dest => dest.Prijs, opt => opt.MapFrom(src => src.PrijsProducten.Where(pp => pp.DatumVanaf <= DateTime.Now)
                    .OrderByDescending(pp => pp.DatumVanaf)
                    .Select(pp => (decimal?)pp.Prijs)
                    .FirstOrDefault()));

            CreateMap<Product, ProductViewModel>()
                .ForMember(dest => dest.CategorieNaam,
                    opt => opt.MapFrom(src => src.Categorie.Naam))
                .ForMember(dest => dest.TypeNaam,
                    opt => opt.MapFrom(src => src.Categorie.Type.Naam))
                .ForMember(dest => dest.Prijs,
                    opt => opt.MapFrom(src => src.PrijsProducten
                        .OrderByDescending(pp => pp.DatumVanaf)
                        .FirstOrDefault().Prijs));

            CreateMap<Product, ProductCreateEditViewModel>()
                .ForMember(dest => dest.Prijs,
                    opt => opt.MapFrom(src => src.PrijsProducten
                        .OrderByDescending(pp => pp.DatumVanaf)
                        .FirstOrDefault().Prijs))
                .ForMember(dest => dest.BeschikbareCategorien,
                    opt => opt.Ignore());

            CreateMap<ProductCreateEditViewModel, Product>()
                .ForMember(dest => dest.Categorie, opt => opt.Ignore())
                .ForMember(dest => dest.PrijsProducten, opt => opt.Ignore())
                .ForMember(dest => dest.Bestellingen, opt => opt.Ignore());

            //Bestelling

            CreateMap<Bestelling, BestellingViewModel>()
                .ForMember(dest => dest.Opmerking, opt => opt.MapFrom(src => src.Opmerking));

            // categorie
            CreateMap<Categorie, CategorieViewModel>()
            .ForMember(dest => dest.TypeNaam, opt => opt.MapFrom(src => src.Type.Naam))
             .ForMember(dest => dest.AantalProducten, opt => opt.MapFrom(src => src.Producten.Count(p => p.Actief)));

            CreateMap<CategorieViewModel, Categorie>();

            CreateMap<Categorie, CategorieCreateEditViewModel>()
                .ForMember(dest => dest.BeschikbareTypes, opt => opt.Ignore());

            CreateMap<CategorieCreateEditViewModel, Categorie>()
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.Producten, opt => opt.Ignore());
            // --- ADMIN RESERVATIES ---
            CreateMap<Reservatie, ReservatieItemViewModel>()
                .ForMember(dest => dest.KlantNaam, opt => opt.MapFrom(src => src.CustomUser.Voornaam + " " + src.CustomUser.Achternaam))
                .ForMember(dest => dest.KlantEmail, opt => opt.MapFrom(src => src.CustomUser.Email))
                .ForMember(dest => dest.Tijdslot, opt => opt.MapFrom(src => src.Tijdslot.Naam));

            CreateMap<Reservatie, ReservatieEditAdminViewModel>()
                .ForMember(dest => dest.KlantNaam, opt => opt.MapFrom(src => src.CustomUser.Voornaam + " " + src.CustomUser.Achternaam))
                .ForMember(dest => dest.KlantEmail, opt => opt.MapFrom(src => src.CustomUser.Email));
        }
    }
}