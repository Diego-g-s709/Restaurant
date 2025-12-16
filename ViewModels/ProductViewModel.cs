namespace Restaurant.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naam")]
        public string Naam { get; set; }

        [Display(Name = "Beschrijving")]
        public string Beschrijving { get; set; }

        [Display(Name = "Categorie")]
        public string CategorieNaam { get; set; }

        [Display(Name = "Type")]
        public string TypeNaam { get; set; }

        [Display(Name = "Prijs")]
        public decimal? Prijs { get; set; }

        [Display(Name = "Allergenen")]
        public string AllergenenInfo { get; set; }

        [Display(Name = "Suggestie")]
        public bool IsSuggestie { get; set; }

        [Display(Name = "Actief")]
        public bool Actief { get; set; }

        public int CategorieId { get; set; }
    }
}