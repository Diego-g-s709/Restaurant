using System.ComponentModel.DataAnnotations;

namespace Restaurant.ViewModels
{
    public class ReviewViewModel
    {
        public int Id { get; set; }

        [Range(1, 5, ErrorMessage = "Geef een score van 1 tot 5 sterren")]
        public int AantalSterren { get; set; }

        public string? Opmerking { get; set; }

        [Required]
        public string Token { get; set; }
    }
}