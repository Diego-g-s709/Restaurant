namespace Restaurant.ViewModels
{
    public class TafelToewijzenViewModel
    {
        // Reservatie informatie
        public int ReservatieId { get; set; }

        public string KlantNaam { get; set; }
        public string KlantEmail { get; set; }
        public string KlantTelefoon { get; set; }
        public DateTime Datum { get; set; }
        public string TijdslotNaam { get; set; }
        public int TijdslotId { get; set; }
        public int AantalPersonen { get; set; }
        public string Opmerking { get; set; }

        // Huidige tafeltoewijzing (als al toegewezen)
        public List<string> HuidigeTafelNummers { get; set; } = new List<string>();

        // Beschikbare tafels
        public List<TafelSelectieViewModel> BeschikbareTafels { get; set; } = new List<TafelSelectieViewModel>();

        // Geselecteerde tafels
        [Required(ErrorMessage = "Selecteer minimaal één tafel")]
        public List<int> GeselecteerdeTafelIds { get; set; } = new List<int>();

        // Berekende waarden
        public int TotaleCapaciteitGeselecteerd { get; set; }

        public bool IsVoldoendeCapaciteit => TotaleCapaciteitGeselecteerd >= AantalPersonen;
    }
}