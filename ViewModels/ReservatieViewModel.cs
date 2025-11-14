namespace Restaurant.ViewModels
{
    public class ReservatieViewModel
    {
        [Required(ErrorMessage = "Selecteer een datum")]
        [DataType(DataType.Date)]
        [Display(Name = "Datum")]
        public DateTime Datum { get; set; }

        [Required(ErrorMessage = "Selecteer een tijdslot")]
        [Display(Name = "Tijdslot")]
        public int TijdSlotId { get; set; }

        [Required(ErrorMessage = "Geef het aantal personen op")]
        [Range(1, 20, ErrorMessage = "Het aantal personen moet tussen 1 en 20 zijn")]
        [Display(Name = "Aantal personen")]
        public int AantalPersonen { get; set; }

        [Display(Name = "Speciale verzoeken of opmerkingen")]
        [StringLength(500, ErrorMessage = "Opmerking mag maximaal 500 karakters bevatten")]
        public string? Opmerking { get; set; }

        public List<TijdslotListViewModel>? BeschikbareTijdsloten { get; set; }
    }
}