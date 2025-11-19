using System.Collections.Generic;

namespace Restaurant.ViewModels
{
    public class BeheerOverzichtViewModel
    {
        public List<MedewerkerListViewModel> Personeel { get; set; } = new List<MedewerkerListViewModel>();

        public List<MedewerkerListViewModel> Klanten { get; set; } = new List<MedewerkerListViewModel>();
    }
}