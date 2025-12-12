using System.Security.Claims;
using System.Data;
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
            var vandaag = DateTime.Today;

            if (roles.Contains("Klant"))
            {
                var bestellingenKlant = await _unitOfWork.BestellingenRepository
                    .GetByKlantIdIncludingProductAndStatusAsync(user.Id);

                return View("BestellingenOverzicht_Klant", bestellingenKlant);
            }

            if (roles.Contains("Kok") || roles.Contains("Ober") || roles.Contains("Eigenaar"))
            {
                var allBestellingen = await _unitOfWork.BestellingenRepository
                    .GetAllIncludingProductAndStatusAsync();

                IEnumerable<Bestelling> bestellingen;

                if (roles.Contains("Kok"))
                {
                    bestellingen = allBestellingen
                        .Where(b => b.Product.Categorie.TypeId != 1)
                        .OrderByDescending(b => b.Id);
                }
                else if (roles.Contains("Ober"))
                {
                    bestellingen = allBestellingen
                        .Where(b => b.Product.Categorie.TypeId == 1)
                        .OrderByDescending(b => b.Id);
                }
                else // Eigenaar
                {
                    bestellingen = allBestellingen
                        .OrderByDescending(b => b.Id);
                }

                var gegroepeerdeBestellingen = new List<BestellingGroepViewModel>();

                foreach (var bestelling in bestellingen
                             .Where(b => b.TijdstipBestelling.HasValue && b.TijdstipBestelling.Value.Date == vandaag))
                {
                    var reservatie = await _unitOfWork.Reservaties
                        .Query()
                        .Include(r => r.Tafellijsten)
                            .ThenInclude(tl => tl.Tafel)
                        .FirstOrDefaultAsync(r => r.Id == bestelling.ReservatieId);

                    var tafelNummers = reservatie?.Tafellijsten
                        .Select(tl => tl.Tafel.TafelNummer)
                        .ToList() ?? new List<string>();

                    gegroepeerdeBestellingen.Add(new BestellingGroepViewModel
                    {
                        ReservatieId = bestelling.ReservatieId,
                        ProductId = bestelling.ProductId,
                        ProductNaam = bestelling.Product.Naam,
                        Bestellingen = new List<Bestelling> { bestelling },
                        Aantal = bestelling.Aantal,
                        TafelNummers = tafelNummers
                    });
                }

                var viewModel = new BestellingenOverzichtViewModel
                {
                    Status1Groepen = gegroepeerdeBestellingen
         .Where(g => g.Bestellingen.OrderByDescending(b => b.Id).First().StatusId == 1)
         .OrderByDescending(g => g.Bestellingen.Max(b => b.Id))  // ⬅️ sorteren!
         .ToList(),

                    Status2Groepen = gegroepeerdeBestellingen
         .Where(g => g.Bestellingen.OrderByDescending(b => b.Id).First().StatusId == 2)
         .OrderByDescending(g => g.Bestellingen.Max(b => b.Id))
         .ToList(),

                    Status3Groepen = gegroepeerdeBestellingen
         .Where(g => g.Bestellingen.OrderByDescending(b => b.Id).First().StatusId == 3)
         .OrderByDescending(g => g.Bestellingen.Max(b => b.Id))
         .ToList()
                };

                return View("BestellingenOverzicht_KokOfOber", viewModel);
            }

            //
            // ZAALVERANTWOORDELIJKE
            //
            if (roles.Contains("Zaalverantwoordelijke")
                //|| roles.Contains("Eigenaar")
                )
            {
                var allBestellingen = await _unitOfWork.BestellingenRepository
                    .GetAllIncludingProductAndStatusAsync();

                var bestellingenZaal = allBestellingen
                    .Where(b => b.ReservatieId == 3)
                    .OrderBy(b => b.Product.Naam);

                return View("BestellingenOverzicht_Zaalverantwoordelijke", bestellingenZaal);
            }

            // default
            return View(new List<Bestelling>());
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int bestellingId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Gebruiker");

            var roles = await _userManager.GetRolesAsync(user);
            bool isOber = roles.Contains("Ober");

            var bestelling = await _unitOfWork.BestellingenRepository
                .GetByIdAsync(bestellingId);

            if (bestelling == null)
                return NotFound();

            // Status 1 → 2 (iedereen die bestellingen beheert)
            if (bestelling.StatusId == 1)
            {
                bestelling.StatusId = 2;
            }
            // Status 2 → 3 (alleen de ober!)
            else if (bestelling.StatusId == 2 && isOber)
            {
                bestelling.StatusId = 3;
            }

            await _unitOfWork.SaveAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Afrekenen([FromBody] AfrekenenRequest request)
        {
            if (request == null)
                return BadRequest();

            var reservatie = await _unitOfWork.Reservaties.GetByIdAsync(request.ReservatieId);
            if (reservatie == null)
                return NotFound();

            // Zet betaald op true (of 1 indien je database int gebruikt)
            reservatie.Bestaald = true;

            // Optioneel: log de betaalmethode
            Console.WriteLine($"Reservatie {request.ReservatieId} betaald via {request.BetaalMethode}");

            await _unitOfWork.SaveAsync();

            return Json(new { success = true });
        }

        // JSON request model
        public class AfrekenenRequest
        {
            public int ReservatieId { get; set; }
            public string BetaalMethode { get; set; }
        }

    }
}