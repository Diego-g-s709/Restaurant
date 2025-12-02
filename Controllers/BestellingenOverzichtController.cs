using Microsoft.AspNetCore.Identity;

namespace Restaurant.Controllers
{
    //Klant
    //public class BestellingenOverzichtController : Controller
    //{
    //    private readonly IUnitOfWork _context;
    //    private readonly UserManager<CustomUser> _userManager;

    //    public BestellingenOverzichtController(IUnitOfWork context, UserManager<CustomUser> userManager)
    //    {
    //        _context = context;
    //        _userManager = userManager;
    //    }

    //    public async Task<IActionResult> Index()
    //    {
    //        var user = await _userManager.GetUserAsync(User);
    //        if (user == null) return RedirectToAction("Login", "Account");

    //        var bestellingen = await _context.BestellingenRepository
    //            .GetByKlantIdIncludingProductAndStatusAsync(user.Id);

    //        return View(bestellingen);
    //    }
    //}

    public class BestellingenOverzichtController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<CustomUser> _userManager;

        public BestellingenOverzichtController(IUnitOfWork unitOfWork, UserManager<CustomUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Gebruiker");

            var roles = await _userManager.GetRolesAsync(user);
            IEnumerable<Bestelling> bestellingen;

            if (roles.Contains("Klant") 
                || roles.Contains("Eigenaar")
                )
            {
                bestellingen = await _unitOfWork.BestellingenRepository
                    .GetByKlantIdIncludingProductAndStatusAsync(user.Id);

                return View("BestellingenOverzicht_Klant", bestellingen);
            }
            else if (roles.Contains("Kok") || roles.Contains("Ober") 
                //|| roles.Contains("Eigenaar")
                )
            {
                var allBestellingen = await _unitOfWork.BestellingenRepository
                    .GetAllIncludingProductAndStatusAsync();

                if (roles.Contains("Kok")
                    //|| roles.Contains("Eigenaar")
                    )
                {
                    // Alleen producten waar TypeId != 1 (dus geen eten)
                    bestellingen = allBestellingen
                        .Where(b => b.Product.Categorie.TypeId != 1)
                        .OrderByDescending(b => b.Id);
                }
                else if (roles.Contains("Ober")
                    //|| roles.Contains("Eigenaar")
                    )
                {
                    // Alleen producten waar TypeId == 1 (alleen eten)
                    bestellingen = allBestellingen
                        .Where(b => b.Product.Categorie.TypeId == 1)
                        .OrderByDescending(b => b.Id);
                }
                else // Eigenaar ziet alles
                {
                    bestellingen = allBestellingen
                        .OrderByDescending(b => b.Id);
                }

                return View("BestellingenOverzicht_KokOfOber", bestellingen);
            }

            else if (roles.Contains("Zaalverantwoordelijke")
                //|| roles.Contains("Eigenaar")
                )
            {
                var allBestellingen = await _unitOfWork.BestellingenRepository
                    .GetAllIncludingProductAndStatusAsync();

                bestellingen = allBestellingen
                    .Where(b => b.ReservatieId == 3)
                    .OrderBy(b => b.Product.Naam);


                return View("BestellingenOverzicht_Zaalverantwoordelijke", bestellingen);
            }
            else
            {
                return View(new List<Bestelling>());
            }
        }


    }
}