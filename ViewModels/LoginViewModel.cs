namespace Restaurant.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is verplicht")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Wachtwoord is verplicht")]
        [DataType(DataType.Password)]
        public string Wachtwoord { get; set; }

        [Display(Name = "Aangemeld blijven?")]
        public bool RememberMe { get; set; }
    }
}