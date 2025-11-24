using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Voornaam is verplicht")]
        public string Voornaam { get; set; }

        [Required(ErrorMessage = "Achternaam is verplicht")]
        public string Achternaam { get; set; }

        [Required(ErrorMessage = "Email is verplicht")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Wachtwoord is verplicht")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Het {0} moet minstens {2} karakters lang zijn.", MinimumLength = 6)]
        public string Wachtwoord { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Bevestig wachtwoord")]
        [Compare("Wachtwoord", ErrorMessage = "Wachtwoorden komen niet overeen.")]
        public string ConfirmWachtwoord { get; set; }

        [Required(ErrorMessage = "Adres is verplicht")]
        public string Adres { get; set; }

        [Required(ErrorMessage = "Huisnummer is verplicht")]
        public string Huisnummer { get; set; }

        [Required(ErrorMessage = "Postcode is verplicht")]
        public string Postcode { get; set; }

        [Required(ErrorMessage = "Gemeente is verplicht")]
        public string Gemeente { get; set; }

        [Required(ErrorMessage = "Land is verplicht")]
        public int LandId { get; set; }

        public SelectList? LandenLijst { get; set; }
    }
}