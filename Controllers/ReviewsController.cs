using Microsoft.AspNetCore.Mvc;

namespace Restaurant.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReviewsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: /Reviews/Invullen?token=abc
        public async Task<IActionResult> Invullen(string token)
        {
            if (string.IsNullOrEmpty(token))
                return View("OngeldigeLink");

            var review = await _unitOfWork.Reviews.GetByTokenAsync(token);

            if (review == null)
                return View("OngeldigeLink");

            if (DateTime.Now > review.GeldigTot)
                return View("Verlopen");

            var vm = _mapper.Map<ReviewViewModel>(review);

            return View(vm);
        }

        // POST: /Reviews/Invullen
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Invullen(ReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Uw review kon niet worden verstuurd. Controleer uw invoer.";
                return View(model);
            }

            var review = await _unitOfWork.Reviews.GetByTokenAsync(model.Token);

            if (review == null)
                return View("OngeldigeLink");

            if (DateTime.Now > review.GeldigTot)
                return View("Verlopen");

            review.AantalSterren = model.AantalSterren;
            review.Opmerking = model.Opmerking;
            review.IsIngevuld = true;

            await _unitOfWork.SaveAsync();
            // Feedback naar gebruiker
            TempData["SuccessMessage"] = "Bedankt voor uw review!";
            return RedirectToAction("Bedankt");
        }

        public IActionResult Bedankt()
        {
            ViewBag.Message = TempData["SuccessMessage"];
            return View();
        }
    }
}