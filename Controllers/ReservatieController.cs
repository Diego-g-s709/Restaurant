using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Services;
using Restaurant.ViewModels;

namespace Restaurant.Controllers
{
    [Authorize]
    public class ReservatieController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly EmailService _emailService;

        public ReservatieController(IUnitOfWork unitOfWork, IMapper mapper, EmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var maxPersonen = await GetParameterIntValue("MaxPersonenPerReservatie", 10);

            var model = new ReservatieViewModel
            {
                Datum = DateTime.Today.AddDays(1),
                MaxAantalPersonen = maxPersonen
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservatieViewModel model)
        {
            // Haal parameters op
            var maxPersonen = await GetParameterIntValue("MaxPersonenPerReservatie", 10);
            var minPersonen = await GetParameterIntValue("MinPersonenPerReservatie", 1);
            var maxDagenVooruit = await GetParameterIntValue("MaxDagenVooruitReserveren", 90);

            model.MaxAantalPersonen = maxPersonen;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //  Check minimum aantal personen
            if (model.AantalPersonen < minPersonen)
            {
                ModelState.AddModelError("AantalPersonen",
                    $"Het minimum aantal personen per reservatie is {minPersonen}");
                return View(model);
            }

            //  Check maximum aantal personen
            if (model.AantalPersonen > maxPersonen)
            {
                ModelState.AddModelError("AantalPersonen",
                    $"Het maximum aantal personen per reservatie is {maxPersonen}");
                return View(model);
            }

            // Check of datum niet in het verleden ligt
            if (model.Datum.Date < DateTime.Today)
            {
                ModelState.AddModelError("Datum",
                    "De datum kan niet in het verleden liggen");
                return View(model);
            }

            // Check of datum niet te ver in de toekomst ligt
            var maxDatum = DateTime.Today.AddDays(maxDagenVooruit);
            if (model.Datum.Date > maxDatum)
            {
                ModelState.AddModelError("Datum",
                    $"U kunt maximaal {maxDagenVooruit} dagen vooruit reserveren (tot {maxDatum:dd/MM/yyyy})");
                return View(model);
            }

            //  Check sluitingsdag
            var isGesloten = await _unitOfWork.Sluitingsdagen
                .IsGeslotenOpDatum(model.Datum.Date);

            if (isGesloten)
            {
                ModelState.AddModelError("Datum",
                    "Het restaurant is gesloten op deze datum");
                return View(model);
            }

            // Alle validaties geslaagd
            TempData["Datum"] = model.Datum.ToString("yyyy-MM-dd");
            TempData["AantalPersonen"] = model.AantalPersonen;

            return RedirectToAction("KiesTijdslot");
        }

        [HttpGet]
        public async Task<IActionResult> KiesTijdslot()
        {
            if (TempData["Datum"] == null || TempData["AantalPersonen"] == null)
            {
                TempData["ErrorMessage"] = "Kies eerst een datum en aantal personen";
                return RedirectToAction("Create");
            }

            var datum = DateTime.Parse(TempData["Datum"].ToString());
            var aantalPersonen = (int)TempData["AantalPersonen"];

            TempData.Keep("Datum");
            TempData.Keep("AantalPersonen");

            var model = new ReservatieViewModel
            {
                Datum = datum,
                AantalPersonen = aantalPersonen,
                BeschikbareTijdsloten = await GetBeschikbareTijdsloten(datum, aantalPersonen)
            };

            // Check of er beschikbare tijdsloten zijn
            if (!model.BeschikbareTijdsloten.Any(t => t.IsBeschikbaar))
            {
                TempData["ErrorMessage"] = "Er zijn geen beschikbare tijdsloten voor deze datum en aantal personen.";
                return RedirectToAction("Create");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KiesTijdslot(ReservatieViewModel model)
        {
            if (model.TijdSlotId == 0)
            {
                TempData["ErrorMessage"] = "Selecteer een tijdslot";
                TempData.Keep("Datum");
                TempData.Keep("AantalPersonen");
                return RedirectToAction("KiesTijdslot");
            }

            TempData["TijdSlotId"] = model.TijdSlotId;
            TempData.Keep("Datum");
            TempData.Keep("AantalPersonen");

            return RedirectToAction("BevestigReservatie");
        }

        private async Task<List<TijdslotListViewModel>> GetBeschikbareTijdsloten(DateTime datum, int aantalPersonen)
        {
            var tijdsloten = await _unitOfWork.Tijdsloten.GetActieveTijdslotenAsync();
            var result = new List<TijdslotListViewModel>();

            bool isWeekdag = datum.DayOfWeek >= DayOfWeek.Monday && datum.DayOfWeek <= DayOfWeek.Friday;

            var maxCapaciteit = await GetParameterIntValue("MaxReservatiesDagelijks", 50);

            foreach (var tijdslot in tijdsloten)
            {
                if (isWeekdag)
                {
                    if (tijdslot.Naam.Contains("lunch", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                // Tel hoeveel personen er al gereserveerd zijn voor dit tijdslot
                var totaalGereserveerdPersonen = await _unitOfWork.Reservaties
                    .GetTotaalGereserveerdPersonenAsync(datum, tijdslot.Id);

                var beschikbareCapaciteit = maxCapaciteit - totaalGereserveerdPersonen;

                var viewModel = _mapper.Map<TijdslotListViewModel>(tijdslot);
                viewModel.IsBeschikbaar = beschikbareCapaciteit >= aantalPersonen;

                result.Add(viewModel);
            }

            return result;
        }

        // STAP 3: Opmerking en bevestiging
        [HttpGet]
        public async Task<IActionResult> BevestigReservatie()
        {
            // Check of alle vorige stappen zijn doorlopen
            if (TempData["Datum"] == null || TempData["AantalPersonen"] == null || TempData["TijdSlotId"] == null)
            {
                TempData["ErrorMessage"] = "Volg eerst alle stappen";
                return RedirectToAction("Create");
            }

            var datum = DateTime.Parse(TempData["Datum"].ToString());
            var aantalPersonen = (int)TempData["AantalPersonen"];
            var tijdSlotId = (int)TempData["TijdSlotId"];

            // Bewaar data
            TempData.Keep("Datum");
            TempData.Keep("AantalPersonen");
            TempData.Keep("TijdSlotId");

            // Haal tijdslot op voor weergave
            var tijdslot = await _unitOfWork.Tijdsloten.GetByIdAsync(tijdSlotId);

            if (tijdslot == null)
            {
                TempData["ErrorMessage"] = "Tijdslot niet gevonden";
                return RedirectToAction("Create");
            }

            var model = new ReservatieViewModel
            {
                Datum = datum,
                AantalPersonen = aantalPersonen,
                TijdSlotId = tijdSlotId,
                BeschikbareTijdsloten = new List<TijdslotListViewModel>
                {
                    new TijdslotListViewModel
                    {
                        Id = tijdslot.Id,
                        Naam = tijdslot.Naam
                    }
                }
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BevestigReservatie(ReservatieViewModel model)
        {
            // Haal alle data op
            if (TempData["Datum"] == null || TempData["AantalPersonen"] == null || TempData["TijdSlotId"] == null)
            {
                TempData["ErrorMessage"] = "Volg eerst alle stappen";
                return RedirectToAction("Create");
            }

            var datum = DateTime.Parse(TempData["Datum"].ToString());
            var aantalPersonen = (int)TempData["AantalPersonen"];
            var tijdSlotId = (int)TempData["TijdSlotId"];

            // check of tijdslot nog beschikbaar is
            var tijdsloten = await GetBeschikbareTijdsloten(datum, aantalPersonen);
            var geselecteerdTijdslot = tijdsloten.FirstOrDefault(t => t.Id == tijdSlotId);

            if (geselecteerdTijdslot == null || !geselecteerdTijdslot.IsBeschikbaar)
            {
                TempData["ErrorMessage"] = "Het geselecteerde tijdslot is niet meer beschikbaar";
                return RedirectToAction("Create");
            }

            var tijdslot = await _unitOfWork.Tijdsloten.GetByIdAsync(tijdSlotId);
            var reservatie = _mapper.Map<Reservatie>(model);

            reservatie.KlantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            reservatie.Datum = datum;
            reservatie.TijdSlotId = tijdSlotId;
            reservatie.AantalPersonen = aantalPersonen;
            reservatie.Bestaald = false;
            reservatie.IsAanwezig = false;
            reservatie.EvaluatieAantalSterren = 0;

            await _unitOfWork.Reservaties.AddAsync(reservatie);
            await _unitOfWork.SaveAsync();

            //  Verstuur bevestigingsmail
            try
            {
                var klantEmail = User.FindFirstValue(ClaimTypes.Email);

                if (!string.IsNullOrEmpty(klantEmail))
                {
                    var subject = "Reservatiebevestiging - Restaurant";

                    var body = $@"Beste klant,
                                    Uw reservatie is succesvol bevestigd!

                                📅 Datum: {datum:dddd dd MMMM yyyy}
                                🕐 Tijdslot: {tijdslot?.Naam ?? "Onbekend"}
                                👥 Aantal personen: {aantalPersonen}";

                    if (!string.IsNullOrEmpty(model.Opmerking))
                    {
                        body += $@"
                        💬 Opmerking: {model.Opmerking}";
                    }

                    body += $@"

                            Reservatienummer: {reservatie.Id}

                        We kijken ernaar uit u te verwelkomen!

                        Met vriendelijke groet,
H                       et Restaurant Team";

                    _emailService.SendEmail(klantEmail, subject, body);
                }
            }
            catch (Exception ex)
            {
                // Log de fout, maar laat de reservatie wel doorgaan
                // De gebruiker heeft zijn reservatie, ook al is de mail niet verstuurd
                Console.WriteLine($"Fout bij versturen email: {ex.Message}");
            }

            TempData.Clear();

            return RedirectToAction("Bevestiging", new { id = reservatie.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Bevestiging(int id)
        {
            var reservatie = await _unitOfWork.Reservaties.GetByIdAsync(id);

            if (reservatie == null || reservatie.KlantId != User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                return NotFound();
            }

            var tijdslot = await _unitOfWork.Tijdsloten.GetByIdAsync(reservatie.TijdSlotId);

            var viewModel = _mapper.Map<ReservatieBevestigingViewModel>(reservatie);
            viewModel.TijdslotNaam = tijdslot?.Naam ?? "Onbekend";

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> MijnReservaties()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "U moet ingelogd zijn om uw reservaties te bekijken";
                return RedirectToAction("Login", "Account");
            }

            var reservaties = await _unitOfWork.Reservaties.GetReservatiesByKlantIdAsync(userId);

            var viewModel = _mapper.Map<List<MijnReservatiesViewModel>>(reservaties);

            return View(viewModel);
        }

        // Helper methods

        private async Task<int> GetParameterIntValue(string naam, int defaultValue)
        {
            var parameter = await _unitOfWork.Parameters.GetByNaamAsync(naam);

            if (parameter != null && int.TryParse(parameter.Waarde, out int waarde))
            {
                return waarde;
            }

            return defaultValue;
        }

        private async Task<string> GetParameterStringValue(string naam, string defaultValue)
        {
            var parameter = await _unitOfWork.Parameters.GetByNaamAsync(naam);
            return parameter?.Waarde ?? defaultValue;
        }

        private async Task<bool> GetParameterBoolValue(string naam, bool defaultValue)
        {
            var parameter = await _unitOfWork.Parameters.GetByNaamAsync(naam);

            if (parameter != null && int.TryParse(parameter.Waarde, out int waarde))
            {
                return waarde == 1;
            }

            return defaultValue;
        }
    }
}