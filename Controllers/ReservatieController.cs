using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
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

            await _unitOfWork.Reservaties.AddAsync(reservatie);
            await _unitOfWork.SaveAsync();

            //  Verstuur bevestigingsmail
            try
            {
                var klantEmail = User.FindFirstValue(ClaimTypes.Email);

                if (!string.IsNullOrWhiteSpace(klantEmail))
                {
                    var subject = "Reservatiebevestiging - Restaurant";

                    var klantMail = new StringBuilder();
                    klantMail.AppendLine("Beste klant,");
                    klantMail.AppendLine("");
                    klantMail.AppendLine("Uw reservatie is succesvol bevestigd!");
                    klantMail.AppendLine("");
                    klantMail.AppendLine($"📅 Datum: {datum:dddd dd MMMM yyyy}");
                    klantMail.AppendLine("");
                    klantMail.AppendLine($"🕐 Tijdslot: {tijdslot?.Naam ?? "Onbekend"}");
                    klantMail.AppendLine("");
                    klantMail.AppendLine($"👥 Aantal personen: {aantalPersonen}");
                    klantMail.AppendLine("");

                    if (!string.IsNullOrWhiteSpace(model.Opmerking))
                    {
                        klantMail.AppendLine($"💬 Opmerking: {model.Opmerking}");
                        klantMail.AppendLine("");
                    }

                    klantMail.AppendLine($"Reservatienummer: {reservatie.Id}");
                    klantMail.AppendLine("");
                    klantMail.AppendLine("We kijken ernaar uit u te verwelkomen!");
                    klantMail.AppendLine("");
                    klantMail.AppendLine("Met vriendelijke groet,");
                    klantMail.AppendLine("");
                    klantMail.AppendLine("Casa Tapas");

                    var mailBody = klantMail
                        .ToString()
                        .Replace("\r\n", "<br>");

                    _emailService.SendEmail(
                        klantEmail,
                        subject,
                        mailBody
                    );
                }
            }
            catch (Exception ex)
            {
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

        // ==========================================
        // ADMIN GEDEELTE (VOOR EIGENAAR)
        // ==========================================

        [HttpGet]
        [Authorize(Roles = "Eigenaar")]
        public async Task<IActionResult> Beheren(DateTime? datum, string status = "Alles")
        {
            var filterDatum = datum ?? DateTime.Today;
            var reservatiesEntity = await _unitOfWork.Reservaties.GetAllWithDetailsAsync(filterDatum);

            var reservatiesLijst = _mapper.Map<List<ReservatieItemViewModel>>(reservatiesEntity);

            if (status == "Ingecheckt")
            {
                reservatiesLijst = reservatiesLijst.Where(r => r.IsAanwezig).ToList();
            }
            else if (status == "Gepland")
            {
                reservatiesLijst = reservatiesLijst.Where(r => !r.IsAanwezig).ToList();
            }

            var model = new ReservatieBeherenViewmodel
            {
                FilterDatum = filterDatum,
                FilterStatus = status,
                Reservaties = reservatiesLijst
            };

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Eigenaar")]
        public async Task<IActionResult> EditAdmin(int id)
        {
            var reservatie = await _unitOfWork.Reservaties.Query()
                .Include(r => r.CustomUser)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservatie == null) return NotFound();

            var model = _mapper.Map<ReservatieEditAdminViewModel>(reservatie);

            var tijdsloten = await _unitOfWork.Tijdsloten.GetAllAsync();
            model.TijdslotenLijst = new SelectList(tijdsloten, "Id", "Naam", reservatie.TijdSlotId);

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Eigenaar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAdmin(ReservatieEditAdminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var ts = await _unitOfWork.Tijdsloten.GetAllAsync();
                model.TijdslotenLijst = new SelectList(ts, "Id", "Naam", model.TijdSlotId);
                return View(model);
            }

            var reservatie = await _unitOfWork.Reservaties.Query()
                .Include(r => r.CustomUser)
                .FirstOrDefaultAsync(r => r.Id == model.Id);

            if (reservatie == null) return NotFound();

            var maxCapaciteit = await GetParameterIntValue("MaxReservatiesDagelijks", 50);

            var huidigeBezetting = await _unitOfWork.Reservaties
                .GetTotaalGereserveerdPersonenAsync(model.Datum, model.TijdSlotId);

            if (reservatie.Datum == model.Datum && reservatie.TijdSlotId == model.TijdSlotId)
            {
                huidigeBezetting -= reservatie.AantalPersonen;
            }

            if ((huidigeBezetting + model.AantalPersonen) > maxCapaciteit)
            {
                TempData["WarningMessage"] = $"LET OP: Restaurant overboekt! " +
                    $"Nieuwe bezetting: {huidigeBezetting + model.AantalPersonen} / {maxCapaciteit} personen.";
            }

            if (reservatie.IsAanwezig && (reservatie.Datum != model.Datum || reservatie.TijdSlotId != model.TijdSlotId))
            {
                string msg = "Let op: Deze klant was al ingecheckt!";
                if (TempData["WarningMessage"] != null)
                    TempData["WarningMessage"] += " " + msg;
                else
                    TempData["WarningMessage"] = msg;
            }

            var gekozenTijdslot = await _unitOfWork.Tijdsloten.GetByIdAsync(model.TijdSlotId);
            if (gekozenTijdslot == null || !gekozenTijdslot.Actief)
            {
                ModelState.AddModelError("TijdSlotId", "Dit tijdslot is niet actief.");
                var ts = await _unitOfWork.Tijdsloten.GetAllAsync();
                model.TijdslotenLijst = new SelectList(ts, "Id", "Naam", model.TijdSlotId);
                return View(model);
            }

            bool isGewijzigd = reservatie.Datum != model.Datum ||
                               reservatie.TijdSlotId != model.TijdSlotId ||
                               reservatie.AantalPersonen != model.AantalPersonen;

            reservatie.Datum = model.Datum;
            reservatie.TijdSlotId = model.TijdSlotId;
            reservatie.AantalPersonen = model.AantalPersonen;
            reservatie.Opmerking = model.Opmerking;
            reservatie.IsAanwezig = model.IsAanwezig;

            _unitOfWork.Reservaties.Update(reservatie);
            await _unitOfWork.SaveAsync();

            if (isGewijzigd)
            {
                try
                {
                    var subject = "Wijziging Reservatie - Casa Tapas";
                    var body = $@"Beste {reservatie.CustomUser.Voornaam},

Uw reservatie is gewijzigd door het restaurant.

Nieuwe details:
Datum: {model.Datum:dd-MM-yyyy}
Tijd: {gekozenTijdslot.Naam}
Personen: {model.AantalPersonen}

Met vriendelijke groet,
Team Casa Tapas";

                    _emailService.SendEmail(reservatie.CustomUser.Email, subject, body);
                    TempData["SuccessMessage"] = "Reservatie gewijzigd en mail verstuurd.";
                }
                catch
                {
                    string mailError = "Wijziging opgeslagen, maar mail kon NIET verstuurd worden.";
                    if (TempData["WarningMessage"] != null)
                        TempData["WarningMessage"] += " " + mailError;
                    else
                        TempData["WarningMessage"] = mailError;
                }
            }
            else
            {
                if (TempData["WarningMessage"] == null)
                {
                    TempData["SuccessMessage"] = "Reservatie bijgewerkt.";
                }
            }

            return RedirectToAction("Beheren", new { datum = model.Datum.ToString("yyyy-MM-dd") });
        }
    }
}