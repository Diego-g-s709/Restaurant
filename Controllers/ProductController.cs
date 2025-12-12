using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Data.UnitOfWork;
using Restaurant.Models;
using Restaurant.ViewModels;

namespace Restaurant.Controllers
{
    [Authorize(Roles = "Ober, Eigenaar")]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            var producten = await _unitOfWork.ProductRepository.GetAllDrankWithCategorieAsync();
            var model = _mapper.Map<IEnumerable<ProductViewModel>>(producten);
            return View(model);
        }

        // GET: Product/Create
        public async Task<IActionResult> Create()
        {
            var model = new ProductCreateEditViewModel
            {
                Actief = true,
                BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetDrankenCategorieen()).ToList()
            };
            return View(model);
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetDrankenCategorieen()).ToList();
                return View(model);
            }

            if (await _unitOfWork.ProductRepository.ProductNaamBestaat(model.Naam))
            {
                ModelState.AddModelError("Naam", "Een product met deze naam bestaat al.");
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetDrankenCategorieen()).ToList();
                return View(model);
            }

            // Map naar Product
            var product = _mapper.Map<Product>(model);
            await _unitOfWork.ProductRepository.AddAsync(product);
            await _unitOfWork.SaveAsync();

            // Maak PrijsProduct aan
            var prijsProduct = new PrijsProduct
            {
                ProductId = product.Id,
                DatumVanaf = DateTime.Now,
                Prijs = model.Prijs
            };

            // Voeg toe via context (geen repository voor PrijsProduct)
            _unitOfWork.GetContext().PrijsProducten.Add(prijsProduct);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Product succesvol toegevoegd aan de kaart.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            var model = _mapper.Map<ProductCreateEditViewModel>(product);
            model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetDrankenCategorieen()).ToList();
            return View(model);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetDrankenCategorieen()).ToList();
                return View(model);
            }

            if (await _unitOfWork.ProductRepository.ProductNaamBestaat(model.Naam, id))
            {
                ModelState.AddModelError("Naam", "Een product met deze naam bestaat al.");
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetDrankenCategorieen()).ToList();
                return View(model);
            }

            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            // Check huidige prijs
            var huidigePrijs = product.PrijsProducten
                .OrderByDescending(pp => pp.DatumVanaf)
                .FirstOrDefault()?.Prijs;

            // Update product
            _mapper.Map(model, product);
            _unitOfWork.ProductRepository.Update(product);

            // Als prijs is gewijzigd, maak nieuw prijsrecord
            if (huidigePrijs != model.Prijs)
            {
                var nieuwePrijs = new PrijsProduct
                {
                    ProductId = product.Id,
                    DatumVanaf = DateTime.Now,
                    Prijs = model.Prijs
                };
                _unitOfWork.GetContext().PrijsProducten.Add(nieuwePrijs);
            }

            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Product succesvol gewijzigd.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            var model = _mapper.Map<ProductViewModel>(product);
            return View(model);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            // Check of product in lopende bestellingen zit
            if (await _unitOfWork.ProductRepository.HeeftLopendeBestellingen(id))
            {
                TempData["ErrorMessage"] = "Dit product kan niet worden verwijderd omdat het gebruikt wordt in lopende bestellingen. Je kunt het product deactiveren in plaats van verwijderen.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            // Soft delete
            product.Actief = false;
            _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Product succesvol verwijderd van de kaart.";
            return RedirectToAction(nameof(Index));
        }
    }
}