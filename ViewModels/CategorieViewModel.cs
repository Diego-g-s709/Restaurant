namespace Restaurant.ViewModels
{
    public class CategorieViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naam")]
        public string Naam { get; set; }

        [Display(Name = "Type")]
        public int TypeId { get; set; }

        [Display(Name = "Type")]
        public string TypeNaam { get; set; }

        [Display(Name = "Aantal producten")]
        public int AantalProducten { get; set; }

        [Display(Name = "Actief")]
        public bool Actief { get; set; }
    }
}