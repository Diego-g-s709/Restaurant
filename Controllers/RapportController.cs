using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Data.UnitOfWork;
using Restaurant.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
                if (periode == "Maand") eind = start.AddMonths(1);
                else if (periode == "Dag") eind = start;
                else eind = start.AddDays(6);
            }
            else
            {
                eind = DateTime.Today;
                if (periode == "Maand") start = eind.AddMonths(-1);
                else if (periode == "Dag") start = eind;
                else start = eind.AddDays(-6);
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
                        var alleBestellingen = groep
                            .Where(r => r.IsAanwezig)
                            .SelectMany(r => r.Bestellingen)
                            .Where(b => b.Product != null)
                            .ToList();

                        foreach (var bestelling in alleBestellingen)
                        {
                            decimal prijs = 0;

                            if (bestelling.Product.PrijsProducten != null && bestelling.Product.PrijsProducten.Any())
                            {
                                var prijsItem = bestelling.Product.PrijsProducten
                                    .Where(p => p.DatumVanaf.HasValue && p.DatumVanaf.Value.Date <= dag.Date)
                                    .OrderByDescending(p => p.DatumVanaf)
                                    .FirstOrDefault();

                                if (prijsItem != null)
                                {
                                    prijs = prijsItem.Prijs;
                                }
                            }

                            waarde += (bestelling.Aantal * prijs);
                        }
                    }
                    omschrijving = $"€ {waarde:N2}";
                }
                else if (type == "Feedback")
                {
                    var feedbackItems = groep?
                        .Where(r => r.Review != null && r.Review.AantalSterren.HasValue)
                        .Select(r => r.Review.AantalSterren.Value)
                        .ToList();

                    waarde = feedbackItems?.Any() == true ? (decimal)feedbackItems.Average() : 0;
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

            if (type == "Feedback")
            {
                var itemsMetWaarde = waarden.Where(w => w > 0);
                model.Gemiddelde = itemsMetWaarde.Any() ? (double)itemsMetWaarde.Average() : 0;
                model.Totaal = 0;
            }
            else
            {
                model.Totaal = waarden.Sum();
                model.Gemiddelde = waarden.Any() ? (double)waarden.Average() : 0;
            }

            if (!model.TabelData.Any())
            {
                TempData["WarningMessage"] = "Geen data gevonden voor deze periode.";
            }

            return View(model);
        }
    }
}