using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Restaurant.ViewModels
{
    public class EditMedewerkerViewModel
    {
        public string Id { get; set; }

        [Required]
        public string Voornaam { get; set; }

        [Required]
        public string Achternaam { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? Adres { get; set; }
        public string? Huisnummer { get; set; }
        public string? Postcode { get; set; }
        public string? Gemeente { get; set; }

        [Required]
        [Display(Name = "Rol")]
        public string RolId { get; set; }

        public SelectList? RollenLijst { get; set; }
    }
}