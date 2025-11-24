using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;

namespace Restaurant.Controllers
{
    public class BestellingenController : Controller
    {
        public IActionResult Index()
        {
            return View();

        }
    }
}