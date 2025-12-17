using System.ComponentModel.DataAnnotations;

namespace Restaurant.ViewModels
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Naam is verplicht")]
        public string Naam { get; set; }

        [Required(ErrorMessage = "Email is verplicht")]
        [EmailAddress(ErrorMessage = "Voer een geldig e-mailadres in")]
        public string Email { get; set; }

        public string Telefoon { get; set; }

        [Required(ErrorMessage = "Bericht is verplicht")]
        public string Bericht { get; set; }
    }
}