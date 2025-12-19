namespace Restaurant.Controllers
{
    [Authorize(Roles = "Kok, Eigenaar")]
    public class GerechtController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GerechtController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var producten = await _unitOfWork.ProductRepository.GetAllGerechtenWithCategorieAsync();
            var model = _mapper.Map<IEnumerable<ProductViewModel>>(producten);
            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            var model = new ProductCreateEditViewModel
            {
                Actief = true,
                BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetGerechtenCategorieen()).ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetGerechtenCategorieen()).ToList();
                return View(model);
            }

            if (await _unitOfWork.ProductRepository.GerechtNaamBestaat(model.Naam))
            {
                ModelState.AddModelError("Naam", "Een gerecht met deze naam bestaat al.");
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetGerechtenCategorieen()).ToList();
                return View(model);
            }

            var product = _mapper.Map<Product>(model);

            _unitOfWork.GetContext().Producten.Add(product);
            await _unitOfWork.SaveAsync();

            var prijsProduct = new PrijsProduct
            {
                ProductId = product.Id,
                DatumVanaf = DateTime.Now,
                Prijs = model.Prijs
            };

            _unitOfWork.GetContext().PrijsProducten.Add(prijsProduct);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Gerecht succesvol toegevoegd.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            var model = _mapper.Map<ProductCreateEditViewModel>(product);
            model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetGerechtenCategorieen()).ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetGerechtenCategorieen()).ToList();
                return View(model);
            }

            if (await _unitOfWork.ProductRepository.GerechtNaamBestaat(model.Naam, id))
            {
                ModelState.AddModelError("Naam", "Een gerecht met deze naam bestaat al.");
                model.BeschikbareCategorien = (await _unitOfWork.ProductRepository.GetGerechtenCategorieen()).ToList();
                return View(model);
            }

            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            var huidigePrijs = product.PrijsProducten
                .OrderByDescending(pp => pp.DatumVanaf)
                .FirstOrDefault()?.Prijs;

            _mapper.Map(model, product);
            _unitOfWork.ProductRepository.Update(product);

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

            TempData["SuccessMessage"] = "Gerecht succesvol gewijzigd.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            var model = _mapper.Map<ProductViewModel>(product);
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdWithDetailsAsync(id);
            if (product == null) return NotFound();

            if (await _unitOfWork.ProductRepository.HeeftLopendeBestellingen(id))
            {
                TempData["ErrorMessage"] = "Dit gerecht kan niet worden verwijderd omdat het gebruikt wordt in lopende bestellingen. Je kunt het gerecht deactiveren in plaats van verwijderen.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            product.Actief = false;
            _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = "Gerecht succesvol verwijderd.";
            return RedirectToAction(nameof(Index));
        }
    }
}