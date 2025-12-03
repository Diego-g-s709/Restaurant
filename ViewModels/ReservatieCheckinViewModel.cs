namespace Restaurant.ViewModels
{
    public class ReservatieCheckInViewModel
    {
        [Required]
        public int ReservatieId { get; set; }

        public string KlantNaam { get; set; }
        public int AantalPersonen { get; set; }
        public string TijdslotNaam { get; set; }
        public string TafelNummers { get; set; }

        public bool HeeftTafelToewijzing { get; set; }

        [StringLength(500)]
        public string? CheckInOpmerking { get; set; }
    }
}