namespace Restaurant.ViewModels
{
    public class NieuweWalkInReservatieViewModel
    {
        [Required(ErrorMessage = "Naam is verplicht")]
        [StringLength(100)]
        public string KlantNaam { get; set; }

        [EmailAddress(ErrorMessage = "Ongeldig emailadres")]
        [StringLength(100)]
        public string KlantEmail { get; set; }

        [Required(ErrorMessage = "Aantal personen is verplicht")]
        [Range(1, 10, ErrorMessage = "Aantal personen moet tussen 1 en 10 zijn")]
        public int AantalPersonen { get; set; }

        [Required(ErrorMessage = "Selecteer een tijdslot")]
        public int TijdslotId { get; set; }

        [StringLength(500)]
        public string? Opmerking { get; set; }

        [Required(ErrorMessage = "Selecteer minimaal één tafel")]
        public List<int> TafelIds { get; set; } = new List<int>();

        public DateTime Datum { get; set; } = DateTime.Today;

        // Voor dropdown
        public List<TijdslotListViewModel> Tijdsloten { get; set; } = new List<TijdslotListViewModel>();

        public List<TafelSelectieViewModel> BeschikbareTafels { get; set; } = new List<TafelSelectieViewModel>();
    }
}