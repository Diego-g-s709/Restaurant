namespace Restaurant.ViewModels
{
    public class MenuViewModel
    {
        public int? TypeId { get; set; }
        public int ProductId { get; set; }
        public string ProductNaam { get; set; }
        public decimal Prijs { get; set; }
        public List<BestellingViewModel> Bestellingen { get; set; } = new();
        public List<ProductMenuViewModel> Producten { get; set; } = new();

        public int ReservatieId { get; set; }
    }


}