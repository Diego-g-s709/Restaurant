namespace Restaurant.ViewModels.BestellingenViewModel
{
    public class BestellingenOverzichtViewModel
    {
        public List<BestellingGroepViewModel> Status1Groepen { get; set; } = new();
        public List<BestellingGroepViewModel> Status2Groepen { get; set; } = new();
        public List<BestellingGroepViewModel> Status3Groepen { get; set; } = new();
    }
}