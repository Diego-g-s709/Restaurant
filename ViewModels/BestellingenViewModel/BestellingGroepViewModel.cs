namespace Restaurant.ViewModels.BestellingenViewModel
{
    public class BestellingGroepViewModel
    {
        public int ProductId { get; set; }
        public string ProductNaam { get; set; }
        public int Aantal { get; set; }
        public List<Bestelling> Bestellingen { get; set; } = new();
        public string? Opmerking { get; set; }
        public List<string> TafelNummers { get; set; } = new();
        public int ReservatieId { get; set; }
    }
}
