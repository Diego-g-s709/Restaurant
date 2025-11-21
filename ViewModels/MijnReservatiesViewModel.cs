using System;

namespace Restaurant.ViewModels
{
    public class MijnReservatiesViewModel
    {
        public int ReservatieId { get; set; }
        public DateTime Datum { get; set; }
        public string TijdslotNaam { get; set; }
        public int AantalPersonen { get; set; }
        public string? Opmerking { get; set; }
        public bool Bestaald { get; set; }
        public bool IsAanwezig { get; set; }

        // Helper properties voor de view
        public bool IsToekomstig => Datum >= DateTime.Today;

        public bool IsVerleden => Datum < DateTime.Today;

        public string StatusBadge
        {
            get
            {
                if (IsVerleden)
                {
                    return IsAanwezig ? "Voltooid" : "Niet verschenen";
                }
                return "Gepland";
            }
        }

        public string StatusBadgeClass
        {
            get
            {
                if (IsVerleden)
                {
                    return IsAanwezig ? "bg-success" : "bg-danger";
                }
                return "bg-primary";
            }
        }
    }
}