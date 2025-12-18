using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Extensions;
using Restaurant.Models;
using Restaurant.ViewModels;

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

            // Controleer of klant mag bestellen
            Reservatie reservatie = null;
            bool canOrder = false;

            if (!string.IsNullOrEmpty(klantId))
            {
                reservatie = await _context.Reservaties.GetByKlantIdReservatie(klantId);
                canOrder = reservatie != null && reservatie.IsAanwezig && reservatie.Bestaald == false;
            }

            // Laad cart uit session
            var cart = canOrder
                ? HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey) ?? new List<BestellingViewModel>()
                : new List<BestellingViewModel>();

            // Voeg product toe indien aanwezig
            if (productId > 0 && !string.IsNullOrEmpty(productNaam) && prijs > 0 && canOrder)
            {
                var existing = cart.FirstOrDefault(b => b.ProductId == productId);
                if (existing != null) existing.Aantal++;
                else cart.Add(new BestellingViewModel
                {
                    ProductId = productId,
                    ProductNaam = productNaam,
                    Aantal = 1,
                    Prijs = prijs,
                    ReservatieId = reservatie.Id,
                    Opmerking = ""
                });

                HttpContext.Session.SetObject(CartSessionKey, cart);
            }

            // Laad types en producten
            ViewBag.Types = await _context.CategorieRepository.GetAllOrderedAsync();
            ViewBag.CanOrder = canOrder;

            int? filterTypeId = typeId == 0 ? null : typeId;
            var producten = await _context.ProductRepository.GetMenuProducts(filterTypeId);
            var mappedProducts = _mapper.Map<List<ProductMenuViewModel>>(producten);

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
            var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reservatie = await _context.Reservaties.GetByKlantIdReservatie(klantId);

            if (reservatie == null || !reservatie.IsAanwezig)
            {
                TempData["ErrorMessage"] = "Je moet eerst ingecheckt zijn om te kunnen bestellen.";
                return RedirectToAction("Index");
            }

            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey) ?? new List<BestellingViewModel>();
            var item = cart.FirstOrDefault(b => b.ProductId == productId);
            if (item != null)
            {
                item.Aantal--;
                if (item.Aantal <= 0) cart.Remove(item);
            }

            HttpContext.Session.SetObject(CartSessionKey, cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> PlaatsBestelling()
        {
            var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reservatie = await _context.Reservaties.GetByKlantIdReservatie(klantId);

            if (reservatie == null || !reservatie.IsAanwezig)
            {
                TempData["ErrorMessage"] = "Je moet eerst ingecheckt zijn om een bestelling te kunnen plaatsen.";
                return RedirectToAction("Index");
            }

            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey) ?? new List<BestellingViewModel>();
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Je winkelwagen is leeg.";
                return RedirectToAction("Index");
            }

            foreach (var b in cart)
            {
                var product = await _context.ProductRepository.GetProductWithPrices(b.ProductId);
                if (product == null) continue;

                var bestelling = new Bestelling
                {
                    ProductId = b.ProductId,
                    Aantal = b.Aantal,
                    TijdstipBestelling = DateTime.Now,
                    StatusId = 1,
                    ReservatieId = reservatie.Id,
                    Opmerking = b.Opmerking
                };

                await _context.BestellingenRepository.AddAsync(bestelling);
            }

            await _context.SaveAsync();
            HttpContext.Session.Remove(CartSessionKey);

            TempData["SuccessMessage"] = "Je bestelling is geplaatst!";
            return RedirectToAction("Index", "BestellingenOverzicht");
        }

        [HttpPost]
        public IActionResult UpdateOpmerking([FromBody] OpmerkingUpdateRequest request)
        {
            var cart = HttpContext.Session
                .GetObject<List<BestellingViewModel>>("cart")
                ?? new List<BestellingViewModel>();

            if (request.Index >= 0 && request.Index < cart.Count)
            {
                cart[request.Index].Opmerking = request.Opmerking;
            }

            HttpContext.Session.SetObject("cart", cart);
            return Ok();
        }

        public class OpmerkingUpdateRequest
        {
            public int Index { get; set; }
            public string Opmerking { get; set; }
        }
    }
}