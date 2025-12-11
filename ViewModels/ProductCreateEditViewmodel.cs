using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Restaurant.ViewModels
{
    public class ProductCreateEditViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Naam is verplicht")]
        [StringLength(255)]
        [Display(Name = "Naam")]
        public string Naam { get; set; }

        [Required(ErrorMessage = "Beschrijving is verplicht")]
        [StringLength(500)]
        [Display(Name = "Beschrijving")]
        public string Beschrijving { get; set; }

        [Required(ErrorMessage = "Categorie is verplicht")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecteer een categorie")]
        [Display(Name = "Categorie")]
        public int CategorieId { get; set; }

        [Required(ErrorMessage = "Prijs is verplicht")]
        [Range(0.01, 999.99, ErrorMessage = "Prijs moet tussen €0,01 en €999,99 zijn")]
        [Display(Name = "Prijs (€)")]
        public decimal Prijs { get; set; }

        [StringLength(500)]
        [Display(Name = "Allergenen informatie")]
        public string AllergenenInfo { get; set; }

        [Display(Name = "Is suggestie van de chef")]
        public bool IsSuggestie { get; set; }

        [Display(Name = "Actief")]
        public bool Actief { get; set; } = true;

        [ValidateNever]  // BELANGRIJK: anders validatie problemen!
        public List<Categorie> BeschikbareCategorien { get; set; } = new List<Categorie>();
    }
}