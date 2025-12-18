using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.Models
{
    [Table("Reviews")]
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