namespace Restaurant.ViewModels
{
    public class CreateEmployeeViewModel
    {
        [Required]
        public string Voornaam { get; set; }

        [Required]
        public string Achternaam { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string? Adres { get; set; }

        [Required]
        public string? Huisnummer { get; set; }

        [Required]
        public string? Postcode { get; set; }

        [Required]
        public string? Gemeente { get; set; }

        [Required]
        public int LandId { get; set; }

        [Required(ErrorMessage = "Rol is verplicht")]
        [Display(Name = "Rol")]
        public string RolId { get; set; }

        public SelectList? LandenLijst { get; set; }
        public SelectList? RollenLijst { get; set; }
    }
}