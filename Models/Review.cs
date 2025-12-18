using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public int ReservatieId { get; set; }
        public Reservatie Reservatie { get; set; }

        [Range(1, 5)]
        public int? AantalSterren { get; set; }

        public string? Opmerking { get; set; }

        [Required]
        public string Token { get; set; } = Guid.NewGuid().ToString("N");

        public DateTime GeldigTot { get; set; }
        public DateTime AangemaaktOp { get; set; } = DateTime.Now;

        public bool IsIngevuld { get; set; } = false;
    }
}