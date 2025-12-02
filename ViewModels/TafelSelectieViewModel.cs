namespace Restaurant.ViewModels
{
    public class TafelSelectieViewModel
    {
        public int Id { get; set; }
        public string Nummer { get; set; }
        public int Capaciteit { get; set; }
        public bool IsBeschikbaar { get; set; }
        public string TafelStatus { get; set; } // "Beschikbaar", "Gereserveerd", "Bezet"
        public bool IsGeselecteerd { get; set; }

        // Extra info voor als tafel al bezet/gereserveerd is
        public string GereserveerdVoor { get; set; } // Naam van andere klant

        public string StatusClass { get; set; } // "available", "reserved", "occupied"
        public string DisplayNaam => $"Tafel {Nummer} ({Capaciteit} pers.)";
    }
}