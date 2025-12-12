using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Extensions;

namespace Restaurant.Controllers
{
    public class MenuController : Controller
    {
        private readonly IUnitOfWork _context;
        private readonly IMapper _mapper;
        private const string CartSessionKey = "cart";

        public MenuController(IUnitOfWork context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(int? typeId, int productId = 0, string productNaam = "", decimal prijs = 0)
        {
            var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1️⃣ Check of klant een actieve reservatie heeft én is ingecheckt
            Reservatie reservatie = null;
            bool canOrder = false;

            if (!string.IsNullOrEmpty(klantId))
            {
                reservatie = await _context.Reservaties.GetByKlantIdReservatie(klantId);
                canOrder = reservatie != null && reservatie.IsAanwezig == true;
            }

            // 2️⃣ Laad cart uit session (alleen als canOrder)
            var cart = new List<BestellingViewModel>();
            if (canOrder)
            {
                cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey)
                       ?? new List<BestellingViewModel>();

                // 3️⃣ Voeg product toe als productId > 0
                if (productId > 0 && !string.IsNullOrEmpty(productNaam) && prijs > 0)
                {
                    var existing = cart.FirstOrDefault(b => b.ProductId == productId);
                    if (existing != null)
                        existing.Aantal++;
                    else
                        cart.Add(new BestellingViewModel
                        {
                            ProductId = productId,
                            ProductNaam = productNaam,
                            Aantal = 1,
                            Prijs = prijs,
                            ReservatieId = reservatie.Id
                        });

                    // Opslaan in session
                    HttpContext.Session.SetObject(CartSessionKey, cart);
                }
            }

            // 4️⃣ Types voor dropdown
            ViewBag.Types = await _context.CategorieRepository.GetAllOrderedAsync();
            ViewBag.CanOrder = canOrder; // ✅ Nieuwe flag voor view

            // 5️⃣ Producten laden op basis van filter
            int? filterTypeId = typeId == 0 ? null : typeId;
            var producten = await _context.ProductRepository.GetMenuProducts(filterTypeId);
            var mappedProducts = _mapper.Map<List<ProductMenuViewModel>>(producten);

            // 6️⃣ ViewModel vullen
            var vm = new MenuViewModel
            {
                Producten = mappedProducts,
                Bestellingen = cart,
                TypeId = typeId ?? 0
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> VerwijderUitCart(int productId)
        {
            // Check of gebruiker mag bestellen
            var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reservatie = await _context.Reservaties.GetByKlantIdReservatie(klantId);

            if (reservatie == null || !reservatie.IsAanwezig)
            {
                TempData["ErrorMessage"] = "Je moet eerst ingecheckt zijn om te kunnen bestellen.";
                return RedirectToAction("Index");
            }

            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey)
                       ?? new List<BestellingViewModel>();

            var item = cart.FirstOrDefault(b => b.ProductId == productId);
            if (item != null)
            {
                item.Aantal--;
                if (item.Aantal <= 0)
                {
                    cart.Remove(item);
                }
            }

            HttpContext.Session.SetObject(CartSessionKey, cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> PlaatsBestelling()
        {
            // Check of gebruiker mag bestellen
            var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reservatie = await _context.Reservaties.GetByKlantIdReservatie(klantId);

            if (reservatie == null || !reservatie.IsAanwezig)
            {
                TempData["ErrorMessage"] = "Je moet eerst ingecheckt zijn om een bestelling te kunnen plaatsen.";
                return RedirectToAction("Index");
            }

            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey)
                       ?? new List<BestellingViewModel>();

            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Je winkelwagen is leeg.";
                return RedirectToAction("Index");
            }

            foreach (var b in cart)
            {
                var product = await _context.ProductRepository.GetProductWithPrices(b.ProductId);
                if (product == null) continue;

                var prijs = product.PrijsProducten
                    .OrderByDescending(pp => pp.DatumVanaf)
                    .FirstOrDefault()?.Prijs ?? 0;

                var bestelling = new Bestelling
                {
                    ProductId = b.ProductId,
                    Aantal = b.Aantal,
                    TijdstipBestelling = DateTime.Now,
                    StatusId = 1,
                    ReservatieId = reservatie.Id // ✅ Gebruik de gevonden reservatie
                };

                await _context.BestellingenRepository.AddAsync(bestelling);
                b.Prijs = prijs;
            }

            await _context.SaveAsync();

            // Clear cart na bestelling
            HttpContext.Session.Remove(CartSessionKey);

            TempData["SuccessMessage"] = "Je bestelling is geplaatst!";
            return RedirectToAction("Index", "BestellingenOverzicht");
        }
    }
}