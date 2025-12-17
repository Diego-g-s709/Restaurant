namespace Restaurant.ViewModels
{
    public class MenuViewModel
    {
        public int? TypeId { get; set; }
        public List<BestellingViewModel> Bestellingen { get; set; } = new();
        public List<ProductMenuViewModel> Producten { get; set; } = new();
    }
}
