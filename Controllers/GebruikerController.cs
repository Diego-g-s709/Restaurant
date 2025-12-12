using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Restaurant.Data.UnitOfWork;
using Restaurant.Models;
using Restaurant.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Restaurant.Services;

namespace Restaurant.Controllers
{
    public class GebruikerController : Controller
    {
        private readonly UserManager<CustomUser> _userManager;
        private readonly SignInManager<CustomUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly EmailService _emailService;

        public GebruikerController(
            UserManager<CustomUser> userManager,
            SignInManager<CustomUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            EmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _emailService = emailService;
        }

        // --- INLOGGEN ---

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    if (!user.Actief)
                    {
                        TempData["ErrorMessage"] = "Dit account is gedeactiveerd. Neem contact op met de beheerder.";
                        return View(model);
                    }

                    var result = await _signInManager.PasswordSignInAsync(
                        user, model.Wachtwoord, model.RememberMe, lockoutOnFailure: false);

                    if (result.Succeeded)
                    {
                        TempData["SuccessMessage"] = $"Welkom terug, {user.Voornaam}!";
                        return RedirectToAction("Index", "Home");
                    }
                }

                TempData["ErrorMessage"] = "Ongeldig e-mailadres of wachtwoord.";
                ModelState.AddModelError(string.Empty, "Ongeldige inlogpoging.");
            }
            return View(model);
        }

        // --- UITLOGGEN ---

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["SuccessMessage"] = "U bent succesvol uitgelogd.";
            return RedirectToAction("Index", "Home");
        }

        // --- REGISTREREN (KLANT) ---

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register()
        {
            var model = new RegisterViewModel
            {
                LandenLijst = new SelectList(
                    await _unitOfWork.LandRepository.Find(l => l.Actief), "Id", "Naam")
            };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _mapper.Map<CustomUser>(model);

                var result = await _userManager.CreateAsync(user, model.Wachtwoord);

                if (result.Succeeded)
                {
                    int userCount = await _userManager.Users.CountAsync();

                    if (userCount == 1)
                    {
                        await _userManager.AddToRoleAsync(user, "Eigenaar");
                    }
                    else
                    {
                        await _userManager.AddToRoleAsync(user, "Klant");
                    }

                    await _signInManager.SignInAsync(user, isPersistent: false);

                    TempData["SuccessMessage"] = "Account succesvol aangemaakt! Welkom bij Casa Tapas.";
                    return RedirectToAction("Index", "Home");
                }
                TempData["ErrorMessage"] = "Er ging iets mis bij het registreren.";
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            model.LandenLijst = new SelectList(
                await _unitOfWork.LandRepository.Find(l => l.Actief), "Id", "Naam", model.LandId);
            return View(model);
        }

        // --- MEDEWERKER AANMAKEN (EIGENAAR) ---

        [HttpGet]
        [Authorize(Roles = "Eigenaar")]
        public async Task<IActionResult> CreateEmployee()
        {
            var model = new CreateEmployeeViewModel
            {
                LandenLijst = new SelectList(
                    await _unitOfWork.LandRepository.Find(l => l.Actief), "Id", "Naam"),
                RollenLijst = new SelectList(
                    await _roleManager.Roles.Where(r => r.Name != "Klant").ToListAsync(), "Id", "Name")
            };
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Eigenaar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _mapper.Map<CustomUser>(model);

                var result = await _userManager.CreateAsync(user);

                if (result.Succeeded)
                {
                    var selectedRole = await _roleManager.FindByIdAsync(model.RolId);
                    if (selectedRole != null)
                    {
                        await _userManager.AddToRoleAsync(user, selectedRole.Name);
                    }

                    TempData["SuccessMessage"] = $"Medewerker {user.Email} is succesvol aangemaakt.";
                    return RedirectToAction("PersoneelIndex");
                }

                TempData["ErrorMessage"] = "Fout bij aanmaken medewerker.";
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            model.LandenLijst = new SelectList(
                await _unitOfWork.LandRepository.Find(l => l.Actief), "Id", "Naam", model.LandId);
            model.RollenLijst = new SelectList(
                await _roleManager.Roles.Where(r => r.Name != "Klant").ToListAsync(), "Id", "Name", model.RolId);
            return View(model);
        }

        // --- WACHTWOORD VERGETEN / RESETTEN ---

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null && user.Actief)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                    var callbackUrl = Url.Action("ResetPassword", "Gebruiker",
                        new { token = token, email = user.Email }, Request.Scheme);

                    // --- MAIL ---
                    try
                    {
                        string subject = "Wachtwoord Herstellen - Casa Tapas";

                        string body = $@"Beste {user.Voornaam},

U heeft een aanvraag gedaan om uw wachtwoord te herstellen.
Klik op de onderstaande link om een nieuw wachtwoord in te stellen:

{callbackUrl}

Heeft u deze aanvraag niet gedaan? Dan kunt u deze mail negeren.

Met vriendelijke groet,
Het Casa Tapas Team";

                        _emailService.SendEmail(user.Email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"FOUT bij mailen: {ex.Message}");
                    }
                }

                return RedirectToAction("ForgotPasswordConfirmation");
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError(string.Empty, "Ongeldige token.");
            }
            var model = new ResetPasswordViewModel { Token = token, Email = email };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Wachtwoord);
                    if (result.Succeeded)
                    {
                        TempData["SuccessMessage"] = "Uw wachtwoord is succesvol gewijzigd. U kunt nu inloggen.";
                        return RedirectToAction("ResetPasswordConfirmation");
                    }

                    TempData["ErrorMessage"] = "Er ging iets mis bij het wijzigen van het wachtwoord.";
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        // --- PERSONEELSBEHEER (EIGENAAR) ---
        [HttpGet]
        [Authorize(Roles = "Eigenaar")]
        public async Task<IActionResult> PersoneelIndex()
        {
            var users = await _userManager.Users.ToListAsync();
            var model = new BeheerOverzichtViewModel();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var roleName = roles.FirstOrDefault() ?? "Geen rol";

                var userViewModel = new MedewerkerListViewModel
                {
                    Id = user.Id,
                    Voornaam = user.Voornaam,
                    Achternaam = user.Achternaam,
                    Email = user.Email,
                    Actief = user.Actief,
                    HuidigeRol = roleName
                };

                if (await _userManager.IsInRoleAsync(user, "Klant"))
                {
                    model.Klanten.Add(userViewModel);
                }
                else
                {
                    model.Personeel.Add(userViewModel);
                }
            }

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Eigenaar")]
        public async Task<IActionResult> EditMedewerker(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var model = _mapper.Map<EditMedewerkerViewModel>(user);

            var roles = await _userManager.GetRolesAsync(user);
            var currentRoleName = roles.FirstOrDefault();

            if (currentRoleName != null)
            {
                var role = await _roleManager.FindByNameAsync(currentRoleName);
                model.RolId = role?.Id;
            }
            model.RollenLijst = new SelectList(
                await _roleManager.Roles.ToListAsync(),
                "Id", "Name", model.RolId);

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Eigenaar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMedewerker(EditMedewerkerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null) return NotFound();

                _mapper.Map(model, user);

                var oldRoles = await _userManager.GetRolesAsync(user);
                var newRole = await _roleManager.FindByIdAsync(model.RolId);

                if (newRole != null && !oldRoles.Contains(newRole.Name))
                {
                    await _userManager.RemoveFromRolesAsync(user, oldRoles);
                    await _userManager.AddToRoleAsync(user, newRole.Name);
                }

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Gegevens succesvol aangepast.";
                    return RedirectToAction("PersoneelIndex");
                }

                TempData["ErrorMessage"] = "Fout bij opslaan wijzigingen.";
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }

            model.RollenLijst = new SelectList(
                await _roleManager.Roles.ToListAsync(),
                "Id", "Name", model.RolId);

            return View(model);
        }

        // --- STATUS WIJZIGEN (ACTIEF/INACTIEF) ---
        [HttpPost]
        [Authorize(Roles = "Eigenaar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                if (user.Email == User.Identity.Name)
                {
                    TempData["ErrorMessage"] = "Je kunt jezelf niet deactiveren!";
                    return RedirectToAction("PersoneelIndex");
                }
                user.Actief = !user.Actief;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    string status = user.Actief ? "geactiveerd" : "gedeactiveerd";
                    TempData["SuccessMessage"] = $"Gebruiker {user.Email} is succesvol {status}.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Fout bij wijzigen status.";
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                }
            }
            return RedirectToAction("PersoneelIndex");
        }
    }
}