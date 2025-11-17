using Microsoft.AspNetCore.Mvc;

namespace Restaurant.Controllers
{
    public class ReservatieController : Controller
    {
        private readonly IUnitOfWork _context;
        private readonly IMapper _mapper;

        public ReservatieController(IUnitOfWork context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        private async Task<int> GetMaxAantalPersonen()
        {
            var parameter = await _context.Parameters
                .GetByNaamAsync("MaxAantalPersonenPerReservatie");

            if (parameter != null && int.TryParse(parameter.Waarde, out int maxPersonen))
            {
                return maxPersonen;
            }

            // Fallback waarde als parameter niet bestaat
            return 10;
        }

        public async Task<IActionResult> Create()
        {
            var maxPersonen = await GetMaxAantalPersonen();

            var model = new ReservatieViewModel
            {
                Datum = DateTime.Today.AddDays(1),
                MaxAantalPersonen = maxPersonen
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NieuweReservatie(ReservatieViewModel model)
        {
            // Haal max personen op voor weergave
            var maxPersonen = await GetMaxAantalPersonen();
            model.MaxAantalPersonen = maxPersonen;

            // Check basis validatie
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Validatie 1: Check maximum aantal personen uit parameter tabel
            if (model.AantalPersonen > maxPersonen)
            {
                ModelState.AddModelError("AantalPersonen",
                    $"Het maximum aantal personen per reservatie is {maxPersonen}");
                return View(model);
            }

            // Validatie 2: Check of aantal personen minimaal 1 is
            if (model.AantalPersonen < 1)
            {
                ModelState.AddModelError("AantalPersonen",
                    "Het aantal personen moet minimaal 1 zijn");
                return View(model);
            }

            // Validatie 3: Check of datum niet in het verleden ligt
            if (model.Datum.Date < DateTime.Today)
            {
                ModelState.AddModelError("Datum",
                    "De datum kan niet in het verleden liggen");
                return View(model);
            }

            // Validatie 4: Check of restaurant gesloten is op deze datum
            var isGesloten = await _context.Sluitingsdagen
                .IsGeslotenOpDatum(model.Datum.Date);

            if (isGesloten)
            {
                ModelState.AddModelError("Datum",
                    "Het restaurant is gesloten op deze datum");
                return View(model);
            }

            // Alle validaties geslaagd - Sla data op in TempData voor volgende stap
            TempData["Datum"] = model.Datum.ToString("yyyy-MM-dd");
            TempData["AantalPersonen"] = model.AantalPersonen;
            TempData["SuccessMessage"] = $"Datum en aantal personen opgeslagen! Datum: {model.Datum:dd/MM/yyyy}, Aantal personen: {model.AantalPersonen}";

            // Voor nu redirect naar Index (later naar Stap2)
            return RedirectToAction("Index");
        }
    }
}