namespace Restaurant.ViewModels
{
    public class ReservatieTafelOverzichtViewModel
    {
        public int Id { get; set; }
        public string KlantNaam { get; set; }
        public string KlantEmail { get; set; }
        public string KlantTelefoon { get; set; }
        public DateTime Datum { get; set; }
        public string TijdslotNaam { get; set; }
        public int AantalPersonen { get; set; }
        public string Opmerking { get; set; }

        // Tafelstatus
        public bool HeeftTafelToewijzing { get; set; }

        public string TafelNummers { get; set; } // "T1, T2"
        public int AantalTafels { get; set; }
        public bool IsAanwezig { get; set; } // Ingecheckt

        public string StatusBadge { get; set; } // "Geen tafel", "Toegewezen", "Ingecheckt"
        public string StatusClass { get; set; } // CSS class
    }
}