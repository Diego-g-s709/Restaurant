namespace Restaurant.Controllers
{
    [Authorize(Roles = "Zaalverantwoordelijke, Eigenaar")]
    public class TafelToewijzingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<CustomUser> _userManager;

        public TafelToewijzingController(IUnitOfWork unitOfWork, IMapper mapper, UserManager<CustomUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> ReservatieLijst(DateTime? datum, int? tijdslotId)
        {
            // Standaard waarden
            var geselecteerdeDatum = datum ?? DateTime.Today;

            // Haal alle tijdsloten op voor de dropdown
            var tijdsloten = await _unitOfWork.Tijdsloten.GetAllAsync();
            var tijdslotenViewModel = _mapper.Map<List<TijdslotListViewModel>>(tijdsloten);

            var model = new TafelToewijzenOverzichtViewModel
            {
                GeselecteerdeDatum = geselecteerdeDatum,
                GeselecteerdTijdslotId = tijdslotId,
                Tijdsloten = tijdslotenViewModel,
                Reservaties = new List<ReservatieTafelOverzichtViewModel>()
            };

            // Als er een tijdslot geselecteerd is, haal de reservaties op
            if (tijdslotId.HasValue)
            {
                var reservaties = await _unitOfWork.Reservaties
                    .GetReservatiesByDatumEnTijdslotAsync(geselecteerdeDatum, tijdslotId.Value);

                // Gebruik AutoMapper om te mappen
                model.Reservaties = _mapper.Map<List<ReservatieTafelOverzichtViewModel>>(reservaties);

                // Bereken statistieken
                model.TotaalReservaties = model.Reservaties.Count;
                model.ReservatiesZonderTafel = model.Reservaties.Count(r => !r.HeeftTafelToewijzing);
                model.ReservatiesMetTafel = model.Reservaties.Count(r => r.HeeftTafelToewijzing && !r.IsAanwezig);
                model.ReservatiesIngecheckt = model.Reservaties.Count(r => r.IsAanwezig);

                // Haal tijdslot naam op
                var tijdslot = tijdsloten.FirstOrDefault(t => t.Id == tijdslotId.Value);
                model.GeselecteerdTijdslotNaam = tijdslot?.Naam ?? "";
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> WijsTafelToe(int id)
        {
            // Haal reservatie op met details
            var reservatie = await _unitOfWork.Reservaties.GetReservatieMetDetailsAsync(id);

            if (reservatie == null)
            {
                TempData["ErrorMessage"] = "Reservatie niet gevonden";
                return RedirectToAction("ReservatieLijst");
            }

            // Check of reservatie al is ingecheckt
            if (reservatie.IsAanwezig)
            {
                TempData["ErrorMessage"] = "Deze reservatie is al ingecheckt en kan niet meer worden gewijzigd";
                return RedirectToAction("ReservatieLijst", new { datum = reservatie.Datum, tijdslotId = reservatie.TijdSlotId });
            }

            // Map reservatie naar viewmodel met AutoMapper
            var model = _mapper.Map<TafelToewijzenViewModel>(reservatie);

            // Haal alleen ACTIEVE tafels op
            var alleTafels = await _unitOfWork.Tafels.GetAlleTafelsAsync();
            var beschikbareTafels = await _unitOfWork.Tafels.GetBeschikbareTafelsAsync(reservatie.Datum.Value, reservatie.TijdSlotId);

            // Map tafels naar viewmodel met AutoMapper
            model.BeschikbareTafels = new List<TafelSelectieViewModel>();

            foreach (var tafel in alleTafels)
            {
                var isBeschikbaar = beschikbareTafels.Any(t => t.Id == tafel.Id);
                var isGeselecteerd = model.GeselecteerdeTafelIds.Contains(tafel.Id);

                // Map met AutoMapper
                var tafelViewModel = _mapper.Map<TafelSelectieViewModel>(tafel);

                // Stel extra properties in die niet gemapped worden
                tafelViewModel.IsBeschikbaar = isBeschikbaar || isGeselecteerd;
                tafelViewModel.IsGeselecteerd = isGeselecteerd;

                // Bepaal status en class
                if (isGeselecteerd)
                {
                    tafelViewModel.TafelStatus = "Geselecteerd";
                    tafelViewModel.StatusClass = "selected";
                }
                else if (isBeschikbaar)
                {
                    tafelViewModel.TafelStatus = "Beschikbaar";
                    tafelViewModel.StatusClass = "available";
                }
                else
                {
                    tafelViewModel.TafelStatus = "Gereserveerd";
                    tafelViewModel.StatusClass = "reserved";
                }

                model.BeschikbareTafels.Add(tafelViewModel);
            }

            // Bereken totale capaciteit van geselecteerde tafels
            model.TotaleCapaciteitGeselecteerd = model.BeschikbareTafels
                .Where(t => t.IsGeselecteerd)
                .Sum(t => t.Capaciteit);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WijsTafelToe(TafelToewijzenViewModel model)
        {
            if (model.GeselecteerdeTafelIds == null || !model.GeselecteerdeTafelIds.Any())
            {
                TempData["ErrorMessage"] = "Selecteer minimaal één tafel";
                return RedirectToAction("WijsTafelToe", new { id = model.ReservatieId });
            }

            // Haal reservatie op
            var reservatie = await _unitOfWork.Reservaties.GetByIdAsync(model.ReservatieId);

            if (reservatie == null)
            {
                TempData["ErrorMessage"] = "Reservatie niet gevonden";
                return RedirectToAction("ReservatieLijst");
            }

            // Check of datum bestaat
            if (!reservatie.Datum.HasValue)
            {
                TempData["ErrorMessage"] = "Reservatie heeft geen geldige datum";
                return RedirectToAction("ReservatieLijst");
            }

            // Check of reservatie al is ingecheckt
            if (reservatie.IsAanwezig)
            {
                TempData["ErrorMessage"] = "Deze reservatie is al ingecheckt en kan niet meer worden gewijzigd";
                return RedirectToAction("ReservatieLijst", new { datum = reservatie.Datum, tijdslotId = reservatie.TijdSlotId });
            }

            // Valideer dat alle geselecteerde tafels beschikbaar zijn
            var bestaandeToewijzingen = await _unitOfWork.TafelLijsten
                .GetTafelToewijzingenByReservatieIdAsync(model.ReservatieId);

            foreach (var tafelId in model.GeselecteerdeTafelIds)
            {
                var isBeschikbaar = await _unitOfWork.Tafels.IsTafelBeschikbaarAsync(
                    tafelId, reservatie.Datum.Value, reservatie.TijdSlotId);

                var isEigenTafel = bestaandeToewijzingen.Any(tl => tl.TafelId == tafelId);

                if (!isBeschikbaar && !isEigenTafel)
                {
                    TempData["ErrorMessage"] = "Één of meerdere geselecteerde tafels zijn niet meer beschikbaar";
                    return RedirectToAction("WijsTafelToe", new { id = model.ReservatieId });
                }
            }

            try
            {
                await _unitOfWork.TafelLijsten.WijsTafelsToeAsync(model.ReservatieId, model.GeselecteerdeTafelIds);
                await _unitOfWork.SaveAsync();

                TempData["SuccessMessage"] = "Tafels succesvol toegewezen";
                return RedirectToAction("ReservatieLijst", new { datum = reservatie.Datum, tijdslotId = reservatie.TijdSlotId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Er is een fout opgetreden bij het toewijzen van tafels";
                return RedirectToAction("WijsTafelToe", new { id = model.ReservatieId });
            }
        }

        [HttpGet]
        public async Task<IActionResult> WalkInReservatie(DateTime? datum, int? tijdslotId)
        {
            var geselecteerdeDatum = datum ?? DateTime.Today;
            var geselecteerdTijdslotId = tijdslotId ?? 0;

            // Haal alle tijdsloten op
            var tijdsloten = await _unitOfWork.Tijdsloten.GetAllAsync();
            var tijdslotenViewModel = _mapper.Map<List<TijdslotListViewModel>>(tijdsloten);

            var model = new NieuweWalkInReservatieViewModel
            {
                Datum = geselecteerdeDatum,
                TijdslotId = geselecteerdTijdslotId,
                Tijdsloten = tijdslotenViewModel,
                BeschikbareTafels = new List<TafelSelectieViewModel>()
            };

            // Als tijdslot geselecteerd is, haal beschikbare tafels op
            if (tijdslotId.HasValue && tijdslotId.Value > 0)
            {
                var alleTafels = await _unitOfWork.Tafels.GetAlleTafelsAsync();
                var beschikbareTafels = await _unitOfWork.Tafels.GetBeschikbareTafelsAsync(geselecteerdeDatum, tijdslotId.Value);

                foreach (var tafel in alleTafels)
                {
                    var isBeschikbaar = beschikbareTafels.Any(t => t.Id == tafel.Id);
                    var tafelViewModel = _mapper.Map<TafelSelectieViewModel>(tafel);

                    tafelViewModel.IsBeschikbaar = isBeschikbaar;
                    tafelViewModel.IsGeselecteerd = false;

                    if (isBeschikbaar)
                    {
                        tafelViewModel.TafelStatus = "Beschikbaar";
                        tafelViewModel.StatusClass = "available";
                    }
                    else
                    {
                        tafelViewModel.TafelStatus = "Gereserveerd";
                        tafelViewModel.StatusClass = "reserved";
                    }

                    model.BeschikbareTafels.Add(tafelViewModel);
                }
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetBeschikbareTafels(DateTime datum, int tijdslotId)
        {
            var alleTafels = await _unitOfWork.Tafels.GetAlleTafelsAsync();
            var beschikbareTafels = await _unitOfWork.Tafels.GetBeschikbareTafelsAsync(datum, tijdslotId);

            var tafels = new List<TafelSelectieViewModel>();
            foreach (var tafel in alleTafels)
            {
                var isBeschikbaar = beschikbareTafels.Any(t => t.Id == tafel.Id);
                var tafelViewModel = _mapper.Map<TafelSelectieViewModel>(tafel);

                tafelViewModel.IsBeschikbaar = isBeschikbaar;
                tafelViewModel.IsGeselecteerd = false;

                if (isBeschikbaar)
                {
                    tafelViewModel.TafelStatus = "Beschikbaar";
                    tafelViewModel.StatusClass = "available";
                }
                else
                {
                    tafelViewModel.TafelStatus = "Gereserveerd";
                    tafelViewModel.StatusClass = "reserved";
                }

                tafels.Add(tafelViewModel);
            }

            return Json(tafels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WalkInReservatie(NieuweWalkInReservatieViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var tijdsloten = await _unitOfWork.Tijdsloten.GetAllAsync();
                model.Tijdsloten = _mapper.Map<List<TijdslotListViewModel>>(tijdsloten);
                return View(model);
            }

            if (model.TafelIds == null || !model.TafelIds.Any())
            {
                TempData["ErrorMessage"] = "Selecteer minimaal één tafel";
                var tijdsloten = await _unitOfWork.Tijdsloten.GetAllAsync();
                model.Tijdsloten = _mapper.Map<List<TijdslotListViewModel>>(tijdsloten);
                return View(model);
            }

            try
            {
                CustomUser user = null;

                // Check of gebruiker al bestaat
                if (!string.IsNullOrEmpty(model.KlantEmail))
                {
                    user = await _userManager.FindByEmailAsync(model.KlantEmail);
                }

                // Maak nieuwe gebruiker aan als deze niet bestaat
                if (user == null)
                {
                    var uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
                    var naamDelen = model.KlantNaam.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var voornaam = naamDelen.Length > 0 ? naamDelen[0] : model.KlantNaam;
                    var achternaam = naamDelen.Length > 1 ? string.Join(" ", naamDelen.Skip(1)) : "";

                    var newUser = new CustomUser
                    {
                        UserName = string.IsNullOrEmpty(model.KlantEmail)
                            ? $"walkin_{uniqueId}@restaurant.local"
                            : model.KlantEmail,
                        Email = string.IsNullOrEmpty(model.KlantEmail)
                            ? $"walkin_{uniqueId}@restaurant.local"
                            : model.KlantEmail,
                        Voornaam = voornaam,
                        Achternaam = achternaam,
                        Actief = true,
                        EmailConfirmed = false,
                        LandId = 1
                    };

                    var password = $"WalkIn{Guid.NewGuid()}!123";
                    var result = await _userManager.CreateAsync(newUser, password);

                    if (!result.Succeeded)
                    {
                        TempData["ErrorMessage"] = $"Fout bij aanmaken klant: {string.Join(", ", result.Errors.Select(e => e.Description))}";

                        var tijdsloten = await _unitOfWork.Tijdsloten.GetAllAsync();
                        model.Tijdsloten = _mapper.Map<List<TijdslotListViewModel>>(tijdsloten);

                        return View(model);
                    }

                    user = newUser;

                    // Wijs rol toe (niet kritiek bij falen)
                    try
                    {
                        await _userManager.AddToRoleAsync(user, "Klant");
                    }
                    catch
                    {
                        // Negeren als rol toewijzen faalt
                    }
                }

                // Maak reservatie aan met AutoMapper
                var reservatie = _mapper.Map<Reservatie>(model);
                reservatie.KlantId = user.Id;

                await _unitOfWork.Reservaties.AddAsync(reservatie);
                await _unitOfWork.SaveAsync();

                // Wijs tafels toe
                await _unitOfWork.TafelLijsten.WijsTafelsToeAsync(reservatie.Id, model.TafelIds);
                await _unitOfWork.SaveAsync();

                TempData["SuccessMessage"] = $"Walk-in reservatie succesvol aangemaakt voor {model.KlantNaam}";

                return RedirectToAction("ReservatieLijst", new { datum = model.Datum.ToString("yyyy-MM-dd"), tijdslotId = model.TijdslotId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Er is een fout opgetreden bij het aanmaken van de walk-in reservatie";

                var tijdsloten = await _unitOfWork.Tijdsloten.GetAllAsync();
                model.Tijdsloten = _mapper.Map<List<TijdslotListViewModel>>(tijdsloten);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckIn(int id)
        {
            var reservatie = await _unitOfWork.Reservaties.GetReservatieMetDetailsAsync(id);

            if (reservatie == null)
            {
                TempData["ErrorMessage"] = "Reservatie niet gevonden";
                return RedirectToAction("ReservatieLijst");
            }

            if (reservatie.IsAanwezig)
            {
                TempData["InfoMessage"] = "Deze reservatie is al ingecheckt";
                return RedirectToAction("ReservatieLijst", new { datum = reservatie.Datum, tijdslotId = reservatie.TijdSlotId });
            }

            if (!reservatie.Tafellijsten.Any())
            {
                TempData["ErrorMessage"] = "Er zijn nog geen tafels toegewezen aan deze reservatie. Wijs eerst tafels toe.";
                return RedirectToAction("WijsTafelToe", new { id = reservatie.Id });
            }

            var model = _mapper.Map<ReservatieCheckInViewModel>(reservatie);

            return View(model);
        }

        // 8. CHECK-IN - POST (NIEUW - VOEG TOE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(ReservatieCheckInViewModel model)
        {
            var reservatie = await _unitOfWork.Reservaties.GetReservatieMetDetailsAsync(model.ReservatieId);

            if (reservatie == null)
            {
                TempData["ErrorMessage"] = "Reservatie niet gevonden";
                return RedirectToAction("ReservatieLijst");
            }

            if (reservatie.IsAanwezig)
            {
                TempData["InfoMessage"] = "Deze reservatie is al ingecheckt";
                return RedirectToAction("ReservatieLijst", new { datum = reservatie.Datum, tijdslotId = reservatie.TijdSlotId });
            }

            if (!reservatie.Tafellijsten.Any())
            {
                TempData["ErrorMessage"] = "Er zijn nog geen tafels toegewezen aan deze reservatie";
                return RedirectToAction("WijsTafelToe", new { id = model.ReservatieId });
            }

            try
            {
                reservatie.IsAanwezig = true;

                if (!string.IsNullOrEmpty(model.CheckInOpmerking))
                {
                    if (!string.IsNullOrEmpty(reservatie.Opmerking))
                    {
                        reservatie.Opmerking += $"\n[Check-in: {model.CheckInOpmerking}]";
                    }
                    else
                    {
                        reservatie.Opmerking = $"[Check-in: {model.CheckInOpmerking}]";
                    }
                }

                _unitOfWork.Reservaties.Update(reservatie);
                await _unitOfWork.SaveAsync();

                var klantNaam = $"{reservatie.CustomUser?.Voornaam} {reservatie.CustomUser?.Achternaam}".Trim();
                TempData["SuccessMessage"] = $"{klantNaam} is succesvol ingecheckt!";

                return RedirectToAction("ReservatieLijst", new { datum = reservatie.Datum, tijdslotId = reservatie.TijdSlotId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Er is een fout opgetreden bij het inchecken";
                return RedirectToAction("CheckIn", new { id = model.ReservatieId });
            }
        }
    }
}