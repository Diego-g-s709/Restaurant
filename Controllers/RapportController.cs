using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Data.UnitOfWork;
using Restaurant.ViewModels;

namespace Restaurant.Controllers
{
    [Authorize(Roles = "Eigenaar")]
    public class RapportController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public RapportController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string type = "Reservaties", string periode = "Week", DateTime? startDatum = null)
        {
            DateTime start;
            DateTime eind;

            if (startDatum.HasValue)
            {
                start = startDatum.Value;

                if (periode == "Maand")
                {
                    eind = start.AddMonths(1);
                }
                else if (periode == "Dag")
                {
                    eind = start;
                }
                else
                {
                    eind = start.AddDays(6);
                }
            }
            else
            {
                eind = DateTime.Today;

                if (periode == "Maand")
                {
                    start = eind.AddMonths(-1);
                }
                else if (periode == "Dag")
                {
                    start = eind;
                }
                else
                {
                    start = eind.AddDays(-6);
                }
            }

            var data = await _unitOfWork.Reservaties.GetRapportDataAsync(start, eind);

            var model = new RapportViewModel
            {
                Type = type,
                Periode = periode,
                StartDatum = start
            };

            var groupedData = data
                .Where(r => r.Datum.HasValue)
                .GroupBy(r => r.Datum.Value.Date)
                .OrderBy(g => g.Key)
                .ToList();

            var labels = new List<string>();
            var waarden = new List<decimal>();
            var tabelRegels = new List<RapportRegel>();

            for (var dag = start; dag <= eind; dag = dag.AddDays(1))
            {
                var groep = groupedData.FirstOrDefault(g => g.Key == dag);
                decimal waarde = 0;
                string omschrijving = "";

                if (type == "Omzet")
                {
                    if (groep != null)
                    {
                        foreach (var reservatie in groep)
                        {
                            if (reservatie.Bestellingen != null)
                            {
                                foreach (var bestelling in reservatie.Bestellingen)
                                {
                                    if (bestelling.Product != null)
                                    {
                                        decimal prijs = 0;
                                        if (bestelling.Product.PrijsProducten != null && bestelling.Product.PrijsProducten.Any())
                                        {
                                            var prijsItem = bestelling.Product.PrijsProducten
                                                .Where(p => p.DatumVanaf <= dag)
                                                .OrderByDescending(p => p.DatumVanaf)
                                                .FirstOrDefault();

                                            if (prijsItem != null)
                                            {
                                                prijs = (decimal)prijsItem.Prijs;
                                            }
                                        }

                                        waarde += (bestelling.Aantal * prijs);
                                    }
                                }
                            }
                        }
                    }
                    omschrijving = $"€ {waarde:N2}";
                }
                else if (type == "Feedback")
                {
                    var feedbackItems = groep?.Where(r => r.EvaluatieAantalSterren > 0).ToList();
                    waarde = feedbackItems?.Any() == true ? (decimal)feedbackItems.Average(r => r.EvaluatieAantalSterren) : 0;
                    omschrijving = $"{waarde:N1} sterren";
                }
                else
                {
                    waarde = groep?.Sum(r => r.AantalPersonen) ?? 0;
                    omschrijving = $"{waarde} personen";
                }

                labels.Add(dag.ToString("dd/MM"));
                waarden.Add(waarde);

                if (waarde > 0 || periode == "Dag")
                {
                    tabelRegels.Add(new RapportRegel { Datum = dag, Waarde = waarde, Omschrijving = omschrijving });
                }
            }

            model.Labels = labels.ToArray();
            model.Waarden = waarden.ToArray();
            model.TabelData = tabelRegels.OrderByDescending(r => r.Datum).ToList();
            model.Totaal = waarden.Sum();
            model.Gemiddelde = waarden.Any() ? (double)waarden.Average() : 0;

            if (!model.TabelData.Any())
            {
                TempData["WarningMessage"] = "Geen data gevonden voor deze periode.";
            }

            return View(model);
        }
    }
}