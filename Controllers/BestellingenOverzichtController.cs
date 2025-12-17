using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Models;
using Restaurant.ViewModels.BestellingenViewModel;

namespace Restaurant.Controllers
{
    public class BestellingenOverzichtController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<CustomUser> _userManager;

        public BestellingenOverzichtController(
            IUnitOfWork unitOfWork,
            UserManager<CustomUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? reservatieId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Gebruiker");

            var roles = await _userManager.GetRolesAsync(user);
            var vandaag = DateTime.Today;

            bool isKok = roles.Contains("Kok");
            bool isOber = roles.Contains("Ober");
            bool isEigenaar = roles.Contains("Eigenaar");

            // ===================== KLANT =====================
            if (roles.Contains("Klant"))
            {
                var bestellingenKlant =
                    await _unitOfWork.BestellingenRepository
                        .GetByKlantIdIncludingProductAndStatusAsync(user.Id);

                return View("BestellingenOverzicht_Klant", bestellingenKlant);
            }

            // ===================== KOK / OBER / EIGENAAR =====================
            if (isKok || isOber || isEigenaar)
            {
                var allBestellingen =
                    await _unitOfWork.BestellingenRepository
                        .GetAllIncludingProductAndStatusAsync();

                allBestellingen = allBestellingen
                    .Where(b => b.TijdstipBestelling.HasValue &&
                                b.TijdstipBestelling.Value.Date == vandaag)
                    .ToList();

                // ===== centrale zicht-regel =====
                Func<Bestelling, bool> magZien = b =>
                {
                    if (isEigenaar)
                        return true;

                    // KOK → alleen eten
                    if (isKok)
                        return b.Product.Categorie.TypeId != 1;

                    // OBER
                    if (isOber)
                    {
                        // status 1 → alleen drank
                        if (b.StatusId == 1)
                            return b.Product.Categorie.TypeId == 1;

                        // status 2 & 3 → alles
                        return true;
                    }

                    return false;
                };

                var gegroepeerdeBestellingen = new List<BestellingGroepViewModel>();

                foreach (var bestelling in allBestellingen.Where(magZien))
                {
                    var reservatie = await _unitOfWork.Reservaties.Query()
                        .Include(r => r.Tafellijsten)
                            .ThenInclude(tl => tl.Tafel)
                        .Include(r => r.CustomUser)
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
                        TafelNummers = tafelNummers,
                        Opmerking = bestelling.Opmerking ?? ""
                    });
                }

                var viewModel = new BestellingenOverzichtViewModel
                {
                    Status1Groepen = gegroepeerdeBestellingen
                        .Where(g => g.Bestellingen.First().StatusId == 1)
                        .OrderByDescending(g => g.Bestellingen.Max(b => b.Id))
                        .ToList(),

                    Status2Groepen = gegroepeerdeBestellingen
                        .Where(g => g.Bestellingen.First().StatusId == 2)
                        .OrderByDescending(g => g.Bestellingen.Max(b => b.Id))
                        .ToList(),

                    Status3Groepen = gegroepeerdeBestellingen
                        .Where(g => g.Bestellingen.First().StatusId == 3)
                        .OrderByDescending(g => g.Bestellingen.Max(b => b.Id))
                        .ToList()
                };

                return View("BestellingenOverzicht_KokOfOber", viewModel);
            }

            // ===================== ZAALVERANTWOORDELIJKE =====================
            if (roles.Contains("Zaalverantwoordelijke"))
            {
                if (reservatieId == null)
                    return View("BestellingenOverzicht_Zaalverantwoordelijke",
                        new List<Bestelling>());

                var bestellingenZaal =
                    await _unitOfWork.BestellingenRepository
                        .GetAllIncludingProductAndStatusAsync();

                bestellingenZaal = bestellingenZaal
                    .Where(b => b.ReservatieId == reservatieId)
                    .OrderBy(b => b.Product.Naam)
                    .ToList();

                var reservatie = await _unitOfWork.Reservaties.Query()
                    .Include(r => r.CustomUser)
                    .FirstOrDefaultAsync(r => r.Id == reservatieId);

                ViewBag.KlantNaam =
                    $"{reservatie?.CustomUser?.Voornaam} {reservatie?.CustomUser?.Achternaam}";

                return View("BestellingenOverzicht_Zaalverantwoordelijke",
                    bestellingenZaal);
            }

            return View(new List<Bestelling>());
        }

        // ===================== STATUS UPDATE =====================
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int bestellingId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Gebruiker");

            var roles = await _userManager.GetRolesAsync(user);
            bool isKok = roles.Contains("Kok");
            bool isOber = roles.Contains("Ober");
            bool isEigenaar = roles.Contains("Eigenaar");

            var bestelling =
                await _unitOfWork.BestellingenRepository
                    .GetByIdAsync(bestellingId);

            if (bestelling == null)
                return NotFound();

            // ===== status 1 → 2 =====
            if (bestelling.StatusId == 1)
            {
                if (isEigenaar)
                {
                    bestelling.StatusId = 2;
                }
                else if (isKok && bestelling.Product.Categorie.TypeId != 1)
                {
                    bestelling.StatusId = 2; // eten
                }
                else if (isOber && bestelling.Product.Categorie.TypeId == 1)
                {
                    bestelling.StatusId = 2; // drank
                }
            }
            // ===== status 2 → 3 =====
            else if (bestelling.StatusId == 2)
            {
                if (isOber || isEigenaar)
                {
                    bestelling.StatusId = 3;
                }
            }

            await _unitOfWork.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        // ===================== AFREKENEN =====================
        [HttpPost]
        public async Task<IActionResult> Afrekenen([FromBody] AfrekenenRequest request)
        {
            if (request == null)
                return BadRequest();

            var reservatie =
                await _unitOfWork.Reservaties.GetByIdAsync(request.ReservatieId);

            if (reservatie == null)
                return NotFound();

            reservatie.Bestaald = true;
            await _unitOfWork.SaveAsync();

            return Json(new { success = true });
        }

        public class AfrekenenRequest
        {
            public int ReservatieId { get; set; }
            public string BetaalMethode { get; set; }
        }
    }
}
