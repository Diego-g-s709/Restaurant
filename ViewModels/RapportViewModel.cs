using System.ComponentModel.DataAnnotations;

namespace Restaurant.ViewModels
{
    public class RapportViewModel
    {
        public string Type { get; set; } = "Reservaties";

        public string Periode { get; set; } = "Week";

        [DataType(DataType.Date)]
        public DateTime StartDatum { get; set; } = DateTime.Today.AddDays(-7);

        // Data voor de grafiek (Chart.js formaat)
        public string[] Labels { get; set; }

        public decimal[] Waarden { get; set; }

        // Data voor de tabel
        public List<RapportRegel> TabelData { get; set; } = new List<RapportRegel>();

        public decimal Totaal { get; set; }

        public double Gemiddelde { get; set; }
    }

    public class RapportRegel
    {
        public DateTime Datum { get; set; }
        public string Omschrijving { get; set; }
        public decimal Waarde { get; set; }
    }
}