using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Services;
using Restaurant.ViewModels;

namespace Restaurant.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EmailService _emailService; // EmailService injecteren
        private readonly IUnitOfWork _unitOfWork;

        // Constructor aanpassen: EmailService toevoegen
        public HomeController(ILogger<HomeController> logger, EmailService emailService, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _emailService = emailService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _unitOfWork.Reviews.Find(
                r => r.IsIngevuld == true,
                r => r.Reservatie,
                r => r.Reservatie.CustomUser
            );

            var vm = new HomeViewModel
            {
                Reviews = reviews
                    .Where(r => r.AantalSterren.HasValue)
                    .OrderByDescending(r => r.AantalSterren)
                    .Take(5)
                    .Select(r => new ReviewHomeViewModel
                    {
                        Voornaam = r.Reservatie.CustomUser.Voornaam,
                        AantalSterren = r.AantalSterren ?? 0,
                        Opmerking = r.Opmerking
                    })
                    .ToList()
            };

            return View(vm);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        // --- CONTACT PAGINA ---

        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        public IActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Stel de inhoud van de mail op
                string subject = $"Nieuw contactbericht van {model.Naam}";
                string body = $@"
                    <h3>Nieuw contactformulier ingediend</h3>
                    <p><strong>Naam:</strong> {model.Naam}</p>
                    <p><strong>Email:</strong> {model.Email}</p>
                    <p><strong>Telefoon:</strong> {model.Telefoon ?? "Niet opgegeven"}</p>
                    <hr />
                    <p><strong>Bericht:</strong></p>
                    <p>{model.Bericht}</p>
                ";

                // Verzend naar het restaurant (pas dit e-mailadres aan naar het echte adres of config instelling)
                string restaurantEmail = "info@casatapas.be";

                bool success = _emailService.SendEmail(restaurantEmail, subject, body);

                if (success)
                {
                    TempData["SuccessMessage"] = "Bedankt voor uw bericht! We nemen zo spoedig mogelijk contact met u op.";
                    return RedirectToAction("Contact");
                }
                else
                {
                    TempData["ErrorMessage"] = "Er is iets misgegaan bij het versturen. Probeer het later opnieuw.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fout bij versturen contactmail");
                TempData["ErrorMessage"] = "Er is een technische fout opgetreden.";
            }

            return View(model);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}