using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Data;
using Restaurant.Services;
using System.Linq;

namespace Restaurant.Controllers
{
    public class MailsController : Controller
    {
        private readonly RestaurantContext _context;
        private readonly EmailService _emailService;

        public MailsController(RestaurantContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // ============================================
        // INDEX: Toon alle mail templates
        // ============================================
        public IActionResult Index()
        {
            var mails = _context.Mails.ToList();
            return View(mails);
        }


        // ============================================
        // CREATE: Nieuwe template aanmaken
        // ============================================
        public IActionResult Create()
        {
            return View(new Mail());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Mail mail)
        {
            if (ModelState.IsValid)
            {
                _context.Mails.Add(mail);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(mail);
        }


        // ============================================
        // EDIT: Template wijzigen
        // ============================================
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var mail = _context.Mails.Find(id);
            if (mail == null) return NotFound();

            return View(mail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Mail mail)
        {
            if (ModelState.IsValid)
            {
                _context.Update(mail);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(mail);
        }


        // ============================================
        // SEND: Email verzenden (GET)
        // ============================================
        public IActionResult Send(int id)
        {
            var mail = _context.Mails.Find(id);
            if (mail == null) return NotFound();

            return View(mail);
        }


        // ============================================
        // SEND: Email verzenden (POST)
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendConfirmed(int id, string ontvangers)
        {
            var mail = _context.Mails.Find(id);
            if (mail == null) return NotFound();

            // Controle emailadres
            if (string.IsNullOrWhiteSpace(ontvangers) || !IsValidEmail(ontvangers))
            {
                ViewBag.Error = "Het ingevoerde emailadres is ongeldig.";
                return View("Send", mail);
            }

            try
            {
                _emailService.SendEmail(ontvangers, mail.Onderwerp, mail.Body);
                ViewBag.Message = "Email succesvol verzonden!";
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Fout bij verzending: {ex.Message}";
            }

            return View("Send", mail);
        }


        // ============================================
        // Helper: Email validatie
        // ============================================
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
