using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Data.UnitOfWork;
using Restaurant.Models;
using Restaurant.ViewModels;

namespace Restaurant.Controllers
{
    public class TafelsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TafelsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: Tafels
        public async Task<IActionResult> Index()
        {
            var tafels = await _unitOfWork.Tafels.GetAllAsync();
            var model = _mapper.Map<IEnumerable<TafelViewModel>>(tafels);
            return View(model);
        }

        // GET: Tafels/Create
        public IActionResult Create()
        {
            return View(new TafelViewModel());
        }

        // POST: Tafels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TafelViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _unitOfWork.Tafels.TafelNummerBestaat(model.TafelNummer))
            {
                ModelState.AddModelError("TafelNummer", "Dit tafelnummer bestaat al.");
                return View(model);
            }

            var tafel = _mapper.Map<Tafel>(model);
            await _unitOfWork.Tafels.AddAsync(tafel);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Tafels/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var tafel = await _unitOfWork.Tafels.GetByIdAsync(id);
            if (tafel == null) return NotFound();

            var model = _mapper.Map<TafelViewModel>(tafel);
            return View(model);
        }

        // POST: Tafels/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TafelViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _unitOfWork.Tafels.TafelNummerBestaat(model.TafelNummer, id))
            {
                ModelState.AddModelError("TafelNummer", "Dit tafelnummer bestaat al.");
                return View(model);
            }

            var tafel = await _unitOfWork.Tafels.GetByIdAsync(id);
            if (tafel == null) return NotFound();

            _mapper.Map(model, tafel);

            _unitOfWork.Tafels.Update(tafel);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Tafels/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var tafel = await _unitOfWork.Tafels.GetByIdAsync(id);
            if (tafel == null) return NotFound();

            var model = _mapper.Map<TafelViewModel>(tafel);
            return View(model);
        }

        // POST: Tafels/Delete
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tafel = await _unitOfWork.Tafels.GetByIdAsync(id);
            if (tafel == null) return NotFound();

            _unitOfWork.Tafels.Delete(tafel);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}