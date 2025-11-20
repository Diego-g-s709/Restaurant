using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;

namespace Restaurant.Controllers
{
    public class BestellingenController : Controller
    {
        private readonly RestaurantContext _context;
        private readonly IMapper _mapper;

        public BestellingenController(RestaurantContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(int productId, string productNaam, decimal prijs, int? typeId, MenuViewModel vm)
        {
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
            ViewBag.Types = await _context.Types
                    .OrderBy(t => t.Naam)
                    .ToListAsync();

            // Basisquery die we kunnen filteren
            var query = _context.Producten
                .Include(p => p.Categorie)
                    .ThenInclude(c => c.Type)
                .Include(p => p.PrijsProducten)
                .Where(p => p.Actief);

            // Filter op typeId
            if (typeId.HasValue)
            {
                query = query.Where(p => p.Categorie.TypeId == typeId.Value);
            }

            if (vm.Producten == null)
            {
                vm.ReservatieId = 1;
                vm.Producten = _mapper.Map<List<ProductMenuViewModel>>(query);
            }

            return View(vm);
        }


        [HttpPost]
        public IActionResult PlaatsBestelling(List<BestellingViewModel> bestellingen)
        {
            foreach( var b in bestellingen)
            {
                var bestelling = new Bestelling();
                _context.Bestellingen.Add(bestelling);
            }

            return View("Index", "Home");
        }


    }
}