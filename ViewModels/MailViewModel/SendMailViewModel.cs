namespace Restaurant.ViewModels.MailViewModel
{
    public class SendMailViewModel
    {
        public int Id { get; set; }

        public string Onderwerp { get; set; }
        public string Body { get; set; }

        [Required(ErrorMessage = "Emailadres is verplicht.")]
        [EmailAddress(ErrorMessage = "Ongeldig emailadres.")]
        public string Ontvanger { get; set; }
    }
}
