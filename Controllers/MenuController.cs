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
            // 1️⃣ Laad cart uit session
            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey)
                       ?? new List<BestellingViewModel>();
            var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Reservatie reservate = await _context.Reservaties.GetByKlantIdReservatie(klantId);
            // 2️⃣ Voeg product toe als productId > 0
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
                        ReservatieId = reservate.Id
                    });

                // Opslaan in session
                HttpContext.Session.SetObject(CartSessionKey, cart);
            }

            // 3️⃣ Types voor dropdown
            ViewBag.Types = await _context.CategorieRepository.GetAllOrderedAsync();

            // 4️⃣ Producten laden op basis van filter
            int? filterTypeId = typeId == 0 ? null : typeId;
            var producten = await _context.ProductRepository.GetMenuProducts(filterTypeId);
            var mappedProducts = _mapper.Map<List<ProductMenuViewModel>>(producten);

            // 5️⃣ ViewModel vullen
            var vm = new MenuViewModel
            {
                Producten = mappedProducts,
                Bestellingen = cart,
                TypeId = typeId ?? 0
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult VerwijderUitCart(int productId)
        {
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
            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey)
                       ?? new List<BestellingViewModel>();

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
                    ReservatieId = b.ReservatieId
                };

                await _context.BestellingenRepository.AddAsync(bestelling);
                b.Prijs = prijs;
            }

            await _context.SaveAsync();

            // Clear cart na bestelling
            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("Index", "BestellingenOverzicht");
        }
    }
}