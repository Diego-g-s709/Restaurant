using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.ViewModels
{
    public class ReservatieBeherenViewmodel
    {
        [DataType(DataType.Date)]
        public DateTime? FilterDatum { get; set; }

        public string FilterStatus { get; set; } = "Alles";

        public List<ReservatieItemViewModel> Reservaties { get; set; } = new List<ReservatieItemViewModel>();
    }

    public class ReservatieItemViewModel
    {
        public int Id { get; set; }
        public DateTime Datum { get; set; }
        public string Tijdslot { get; set; }
        public string KlantNaam { get; set; }
        public string KlantEmail { get; set; }
        public int AantalPersonen { get; set; }
        public bool IsAanwezig { get; set; }
    }

    public class ReservatieEditAdminViewModel
    {
        public int Id { get; set; }
        public string KlantNaam { get; set; }
        public string KlantEmail { get; set; }

        [Required(ErrorMessage = "Datum is verplicht")]
        [DataType(DataType.Date)]
        public DateTime Datum { get; set; }

        [Required]
        public int TijdSlotId { get; set; }

        [Required]
        [Range(1, 50, ErrorMessage = "Tussen 1 en 50 personen")]
        public int AantalPersonen { get; set; }

        public string? Opmerking { get; set; }
        public bool IsAanwezig { get; set; }

        public SelectList? TijdslotenLijst { get; set; }
    }
}