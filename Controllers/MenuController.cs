using Microsoft.AspNetCore.Mvc;

namespace Restaurant.Controllers
{
    public class MenuController : Controller
    {
        private readonly IUnitOfWork _context;
        private readonly IMapper _mapper;

        public MenuController(IUnitOfWork context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(
         int productId,
         string productNaam,
         decimal prijs,
         int? typeId,
         MenuViewModel vm)
        {
            // Add to order list
            if (productId > 0 && !string.IsNullOrEmpty(productNaam) && prijs > 0)
            {
                var existing = vm.Bestellingen.FirstOrDefault(b => b.ProductId == productId);

                if (existing != null)
                    existing.Aantal++;
                else
                    vm.Bestellingen.Add(new BestellingViewModel
                    {
                        ProductId = productId,
                        ProductNaam = productNaam,
                        Aantal = 1,
                        Prijs = prijs
                    });
            }

            // Types voor dropdown
            ViewBag.Types = await _context.CategorieRepository.GetAllOrderedAsync();

            // Get products through repository (correct)
            var producten = await _context.ProductRepository.GetMenuProducts(typeId);

            if (vm.Producten == null)
            {
                vm.ReservatieId = 1;
                vm.Producten = _mapper.Map<List<ProductMenuViewModel>>(producten);
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> PlaatsBestelling(List<BestellingViewModel> bestellingen)
        {
            foreach (var b in bestellingen)
            {
                // Fetch the product along with its prices
                var product = await _context.ProductRepository.GetProductWithPrices(b.ProductId);

                if (product == null)
                    continue; // skip invalid product

                // Get the latest price
                var prijs = product.PrijsProducten
                    .OrderByDescending(pp => pp.DatumVanaf)
                    .FirstOrDefault()?.Prijs ?? 0;

                // Create Bestelling
                var bestelling = new Bestelling
                {
                    ProductId = b.ProductId,
                    Aantal = b.Aantal,
                    TijdstipBestelling = DateTime.Now,
                    StatusId = 1, // or whatever default status
                    ReservatieId = b.ReservatieId // make sure this exists in your VM
                };

                // Add to repository
                await _context.BestellingenRepository.AddAsync(bestelling);

                // Optionally, you can store the price in a view model or invoice later
                b.Prijs = prijs;

                Console.WriteLine($"Bestelling: ProductId={b.ProductId}, Aantal={b.Aantal}, Prijs={prijs}");
            }

            _context.SaveChanges();

            return RedirectToAction("Index");

        }
    }
}
