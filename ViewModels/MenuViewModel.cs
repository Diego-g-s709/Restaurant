namespace Restaurant.ViewModels
{
    public class MenuViewModel
    {
        public int ReservatieId { get; set; }
        public IEnumerable<ProductMenuViewModel> Producten { get; set; }
        public List<BestellingViewModel> Bestellingen { get; set; } = new List<BestellingViewModel>();
    }
}