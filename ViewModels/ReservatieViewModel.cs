namespace Restaurant.ViewModels
{
    public class ReservatieViewModel
    {
        [Required(ErrorMessage = "Selecteer een datum.")]
        [DataType(DataType.Date)]
        public DateTime Datum { get; set; }

        [Required(ErrorMessage = "Selecteer een tijdlot.")]
        public int TijdslotId { get; set; }

        [Required(ErrorMessage = "Geef het aantal pesonen op")]
        [Range(1, 6, ErrorMessage = "Het aanal personen moet tussen 1 en 6 zijn")]
        public int AantalPersonen { get; set; }

        public List<TijdslotSelectieViewModel>? BeschikbareTijdsloten { get; set; }
    }
}