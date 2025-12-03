namespace Restaurant.ViewModels.BestellingenViewModel
{
    public class BestellingGroepViewModel
    {
        public int ProductId { get; set; }
        public string ProductNaam { get; set; }
        public int Aantal { get; set; }
        public List<Bestelling> Bestellingen { get; set; }
    }
}