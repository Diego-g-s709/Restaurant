namespace Restaurant.ViewModels
{
    public class TafelToewijzenOverzichtViewModel
    {
        public DateTime GeselecteerdeDatum { get; set; } = DateTime.Today;
        public int? GeselecteerdTijdslotId { get; set; }
        public string GeselecteerdTijdslotNaam { get; set; }

        public List<TijdslotListViewModel> Tijdsloten { get; set; } = new List<TijdslotListViewModel>();
        public List<ReservatieTafelOverzichtViewModel> Reservaties { get; set; } = new List<ReservatieTafelOverzichtViewModel>();

        public int TotaalReservaties { get; set; }
        public int ReservatiesZonderTafel { get; set; }
        public int ReservatiesMetTafel { get; set; }
        public int ReservatiesIngecheckt { get; set; }
    }
}