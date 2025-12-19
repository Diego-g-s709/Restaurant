using System.Security.Claims;
using System.Text;
using Restaurant.Extensions;
using Restaurant.Services;

namespace Restaurant.Controllers
{
    public class MenuController : Controller
    {
        private readonly IUnitOfWork _context;
        private readonly IMapper _mapper;
        private readonly EmailService _emailService;

        private const string CartSessionKey = "cart";

        public MenuController(
            IUnitOfWork context,
            IMapper mapper,
            EmailService emailService)
        {
            _context = context;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index(int? typeId, int productId = 0, string productNaam = "", decimal prijs = 0)
        {
            var klantId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Reservatie reservatie = null;
            bool canOrder = false;

            if (!string.IsNullOrEmpty(klantId))
            {
                reservatie = await _context.Reservaties.GetByKlantIdReservatie(klantId);
                canOrder = reservatie != null && reservatie.IsAanwezig && reservatie.Bestaald != true;
            }

            var cart = canOrder
                ? HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey) ?? new List<BestellingViewModel>()
                : new List<BestellingViewModel>();

            if (productId > 0 && !string.IsNullOrEmpty(productNaam) && prijs > 0 && canOrder)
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
                        ReservatieId = reservatie.Id,
                        Opmerking = ""
                    });

                HttpContext.Session.SetObject(CartSessionKey, cart);
            }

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

            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey)
                       ?? new List<BestellingViewModel>();

            var item = cart.FirstOrDefault(b => b.ProductId == productId);
            if (item != null)
            {
                item.Aantal--;
                if (item.Aantal <= 0)
                    cart.Remove(item);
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

            var cart = HttpContext.Session.GetObject<List<BestellingViewModel>>(CartSessionKey)
                       ?? new List<BestellingViewModel>();

            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Je winkelwagen is leeg.";
                return RedirectToAction("Index");
            }

            foreach (var b in cart)
            {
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

            // ================================
            // DEBUG / KEUKEN OVERZICHT
            // ================================

            var sb = new StringBuilder();
            sb.AppendLine("=== NIEUWE BESTELLING ===");
            sb.AppendLine($"Reservatie ID: {reservatie.Id}");
            sb.AppendLine($"Klant ID: {klantId}");
            sb.AppendLine($"Tijdstip: {DateTime.Now}");
            sb.AppendLine("");
            sb.AppendLine("Bestelde items:");

            decimal totaal = 0;

            foreach (var item in cart)
            {
                var product = await _context.ProductRepository.GetProductWithPrices(item.ProductId);
                if (product == null) continue;

                var prijs = product.PrijsProducten?.FirstOrDefault()?.Prijs ?? 0;
                var subtotaal = prijs * item.Aantal;
                totaal += subtotaal;

                sb.AppendLine($"- {product.Naam}");
                sb.AppendLine($"  Aantal: {item.Aantal}");
                sb.AppendLine($"  Prijs: €{prijs:0.00}");
                sb.AppendLine($"  Subtotaal: €{subtotaal:0.00}");

                if (!string.IsNullOrWhiteSpace(item.Opmerking))
                    sb.AppendLine($"  Opmerking: {item.Opmerking}");

                sb.AppendLine("");
            }

            sb.AppendLine($"TOTAAL: €{totaal:0.00}");
            sb.AppendLine("==========================");

            TempData["DebugBestelling"] = sb.ToString();

            // ================================
            // KLANTMAIL (via EmailService)
            // ================================

            var klantMail = new StringBuilder();
            klantMail.AppendLine("Beste klant,");
            klantMail.AppendLine("");
            klantMail.AppendLine("Bedankt voor je bestelling!");
            klantMail.AppendLine("");
            klantMail.AppendLine("Hieronder vind je een overzicht:");
            klantMail.AppendLine("");

            decimal klantTotaal = 0;
            foreach (var item in cart)
            {
                var product = await _context.ProductRepository.GetProductWithPrices(item.ProductId);
                if (product == null) continue;

                var prijs = product.PrijsProducten?.FirstOrDefault()?.Prijs ?? 0;
                var subtotaal = prijs * item.Aantal;
                klantTotaal += subtotaal;

                var regel = new StringBuilder();
                regel.Append($"{item.Aantal}x {product.Naam}");

                if (!string.IsNullOrWhiteSpace(item.Opmerking))
                {
                    regel.Append($" | Opmerking: {item.Opmerking}");
                }

                regel.Append($" | €{subtotaal:0.00}");

                klantMail.AppendLine(regel.ToString());
                klantMail.AppendLine("");

            }

            klantMail.AppendLine($"Totaal: €{klantTotaal:0.00}");
            klantMail.AppendLine("");
            klantMail.AppendLine("Smakelijk!");
            klantMail.AppendLine("Casa Tapas");

            var klantEmail = User.Identity?.Name;

            try
            {
                if (!string.IsNullOrWhiteSpace(klantEmail))
                {
                    var mailBody = klantMail
                .ToString()
                .Replace("\r\n", "<br>");

                    _emailService.SendEmail(
                        klantEmail,
                        "Bevestiging van je bestelling",
                        mailBody
                    );

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("MAIL FOUT (bestelling is wel geplaatst): " + ex.Message);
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
                .GetObject<List<BestellingViewModel>>(CartSessionKey)
                ?? new List<BestellingViewModel>();

            if (request.Index >= 0 && request.Index < cart.Count)
            {
                cart[request.Index].Opmerking = request.Opmerking;
            }

            HttpContext.Session.SetObject(CartSessionKey, cart);
            return Ok();
        }

        public class OpmerkingUpdateRequest
        {
            public int Index { get; set; }
            public string Opmerking { get; set; }
        }
    }
}