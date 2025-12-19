using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Data.UnitOfWork;
using Restaurant.Models;
using Restaurant.ViewModels;

namespace Restaurant.Controllers
{
    [Authorize(Roles = "Kok, Eigenaar")]
    public class CategorieController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategorieController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: Categorie
        public async Task<IActionResult> Index()
        {
            var categorieen = await _unitOfWork.CategorieRepository.GetAllWithTypeAsync();
            var model = _mapper.Map<IEnumerable<CategorieViewModel>>(categorieen);
            return View(model);
        }

        // GET: Categorie/Create
        public async Task<IActionResult> Create()
        {
            var model = new CategorieCreateEditViewModel
            {
                Actief = true,
                BeschikbareTypes = (await _unitOfWork.CategorieRepository.GetActieveTypesAsync()).ToList()
            };
            return View(model);
        }

        // POST: Categorie/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategorieCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BeschikbareTypes = (await _unitOfWork.CategorieRepository.GetActieveTypesAsync()).ToList();
                return View(model);
            }

            if (await _unitOfWork.CategorieRepository.CategorieNaamBestaat(model.Naam))
            {
                ModelState.AddModelError("Naam", "Een categorie met deze naam bestaat al.");
                model.BeschikbareTypes = (await _unitOfWork.CategorieRepository.GetActieveTypesAsync()).ToList();
                return View(model);
            }

            var categorie = _mapper.Map<Categorie>(model);
            await _unitOfWork.CategorieRepository.AddAsync(categorie);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Categorie succesvol toegevoegd.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Categorie/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var categorie = await _unitOfWork.CategorieRepository.GetByIdAsync(id);
            if (categorie == null) return NotFound();

            var model = _mapper.Map<CategorieCreateEditViewModel>(categorie);
            model.BeschikbareTypes = (await _unitOfWork.CategorieRepository.GetActieveTypesAsync()).ToList();
            return View(model);
        }

        // POST: Categorie/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategorieCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BeschikbareTypes = (await _unitOfWork.CategorieRepository.GetActieveTypesAsync()).ToList();
                return View(model);
            }

            if (await _unitOfWork.CategorieRepository.CategorieNaamBestaat(model.Naam, id))
            {
                ModelState.AddModelError("Naam", "Een categorie met deze naam bestaat al.");
                model.BeschikbareTypes = (await _unitOfWork.CategorieRepository.GetActieveTypesAsync()).ToList();
                return View(model);
            }

            var categorie = await _unitOfWork.CategorieRepository.GetByIdAsync(id);
            if (categorie == null) return NotFound();

            _mapper.Map(model, categorie);
            _unitOfWork.CategorieRepository.Update(categorie);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Categorie succesvol gewijzigd.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Categorie/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var categorie = await _unitOfWork.CategorieRepository.GetByIdWithDetailsAsync(id);
            if (categorie == null) return NotFound();

            var model = _mapper.Map<CategorieViewModel>(categorie);
            return View(model);
        }

        // POST: Categorie/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categorie = await _unitOfWork.CategorieRepository.GetByIdWithDetailsAsync(id);
            if (categorie == null) return NotFound();

            if (categorie.Producten.Any(p => p.Actief))
            {
                TempData["ErrorMessage"] = "Deze categorie bevat nog actieve producten en kan niet worden verwijderd. Verplaats eerst alle producten naar een andere categorie of deactiveer ze.";
                var productNamen = categorie.Producten.Where(p => p.Actief).Select(p => p.Naam).ToList();
                TempData["Producten"] = productNamen;
                return RedirectToAction(nameof(Delete), new { id });
            }

            categorie.Actief = false;
            _unitOfWork.CategorieRepository.Update(categorie);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Categorie succesvol verwijderd.";
            return RedirectToAction(nameof(Index));
        }
    }
}