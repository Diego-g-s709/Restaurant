using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.Data.Repository
{
    public interface IReservatieRepository : IGenericRepository<Reservatie>
    {
        Task<int> GetTotaalGereserveerdPersonenAsync(DateTime datum, int tijdslotId);

        Task<List<Reservatie>> GetReservatiesByKlantIdAsync(string klantId);

        Task<List<Reservatie>> GetAllWithDetailsAsync(DateTime? datum);

        Task<List<Reservatie>> GetReservatiesByDatumEnTijdslotAsync(DateTime datum, int tijdslotId);

        Task<Reservatie> GetReservatieMetDetailsAsync(int reservatieId);

        Task<List<Reservatie>> GetReservatiesZonderTafelAsync(DateTime datum, int tijdslotId);

        Task<List<Reservatie>> GetReservatiesVandaagAsync();

        Task<Reservatie> GetByKlantIdReservatie(string klantId);

        Task<List<Reservatie>> GetRapportDataAsync(DateTime start, DateTime eind);
        IQueryable<Reservatie> Query();
    }
}