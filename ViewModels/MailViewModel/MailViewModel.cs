using System.ComponentModel.DataAnnotations;

namespace Restaurant.ViewModels.MailViewModel
{
    public class MailViewModel
    {
        public int Id { get; set; }
        public string Onderwerp { get; set; }
        public string Body { get; set; }
        public string Naam { get; set; }
    }

}