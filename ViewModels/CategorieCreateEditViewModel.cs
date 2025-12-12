using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Restaurant.ViewModels
{
    public class CategorieCreateEditViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Categorienaam is verplicht")]
        [StringLength(255)]
        [Display(Name = "Naam")]
        public string Naam { get; set; }

        [Required(ErrorMessage = "Type is verplicht")]
        [Display(Name = "Type")]
        public int TypeId { get; set; }

        [Display(Name = "Actief")]
        public bool Actief { get; set; } = true;

        [ValidateNever]
        public List<CategorieType> BeschikbareTypes { get; set; }
    }
}