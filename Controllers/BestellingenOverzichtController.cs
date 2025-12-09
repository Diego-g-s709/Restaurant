using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Restaurant.ViewModels.BestellingenViewModel;

namespace Restaurant.Controllers
{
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

            //
            // KLANT
            //
            if (roles.Contains("Klant")
                //|| roles.Contains("Eigenaar")
                )
            {
                var bestellingenKlant = await _unitOfWork.BestellingenRepository
                    .GetByKlantIdIncludingProductAndStatusAsync(user.Id);

                return View("BestellingenOverzicht_Klant", bestellingenKlant);
            }

            //
            // KOK / OBER / EIGENAAR
            //
            if (roles.Contains("Kok") || roles.Contains("Ober")
                || roles.Contains("Eigenaar")
                )
            {
                var allBestellingen = await _unitOfWork.BestellingenRepository
                    .GetAllIncludingProductAndStatusAsync();

                IEnumerable<Bestelling> bestellingen;

                if (roles.Contains("Kok")
                    //|| roles.Contains("Eigenaar")
                    )
                {
                    // Kok: geen TypeId 1
                    bestellingen = allBestellingen
                        .Where(b => b.Product.Categorie.TypeId != 1)
                        .OrderByDescending(b => b.Id);
                }
                else if (roles.Contains("Ober")
                    //|| roles.Contains("Eigenaar")
                    )
                {
                    // Ober: alleen TypeId 1
                    bestellingen = allBestellingen
                        .Where(b => b.Product.Categorie.TypeId == 1)
                        .OrderByDescending(b => b.Id);
                }
                else
                {
                    // Eigenaar: alles
                    bestellingen = allBestellingen
                        .OrderByDescending(b => b.Id);
                }

                var vandaag = DateTime.Today;

                // GROEPEREN alleen van vandaag
                var gegroepeerdeBestellingen = bestellingen
                    .Where(b => b.TijdstipBestelling.HasValue && b.TijdstipBestelling.Value.Date == vandaag)
                    .GroupBy(b => new { b.ProductId, b.Product.Naam })
                    .Select(g => new BestellingGroepViewModel
                    {
                        ProductId = g.Key.ProductId,
                        ProductNaam = g.Key.Naam,
                        Bestellingen = g.ToList(),
                        Aantal = g.Sum(b => b.Aantal) // ✅ optellen van alle stuks
                    })
                    .OrderByDescending(x => x.Bestellingen.Max(b => b.Id))
                    .ToList();

                return View("BestellingenOverzicht_KokOfOber", gegroepeerdeBestellingen);
            }

            //
            // ZAALVERANTWOORDELIJKE
            //
            if (roles.Contains("Zaalverantwoordelijke")
                //|| roles.Contains("Eigenaar")
                )
            {
                var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Reservatie reservate = await _unitOfWork.Reservaties.GetByKlantIdReservatie(klantId);

                var allBestellingen = await _unitOfWork.BestellingenRepository
                    .GetAllIncludingProductAndStatusAsync();

                var bestellingenZaal = allBestellingen
                    .Where(b => b.ReservatieId == reservate.Id)
                    .OrderBy(b => b.Product.Naam);

                return View("BestellingenOverzicht_Zaalverantwoordelijke", bestellingenZaal);
            }

            // default
            return View(new List<Bestelling>());
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int bestellingId)
        {
            var bestelling = await _unitOfWork.BestellingenRepository
                .GetByIdAsync(bestellingId);

            if (bestelling == null)
                return NotFound();

            // Alleen verhogen van 1 → 2
            if (bestelling.StatusId == 1)
            {
                bestelling.StatusId = 2;
            }
            await _unitOfWork.SaveAsync();

            return RedirectToAction("Index");
        }
    }
}