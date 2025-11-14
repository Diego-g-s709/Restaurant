namespace Restaurant.ViewModels
{
    public class ReservatieBevestigingViewModel
    {
        public int ReservatieId { get; set; }
        public DateTime Datum { get; set; }
        public string TijdslotNaam { get; set; }
        public string? Opmerking { get; set; }
        public int AantalPersonen { get; set; }
    }
}