using Microsoft.EntityFrameworkCore;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.Data.Repository
{
    public class ReservatieRepository : GenericRepository<Reservatie>, IReservatieRepository
    {
        private readonly RestaurantContext _context;

        public ReservatieRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Reservatie>> GetAllWithDetailsAsync(DateTime? datum)
        {
            var query = _context.Reservaties
                .Include(r => r.CustomUser)
                .Include(r => r.Tijdslot)
                .AsQueryable();

            if (datum.HasValue)
            {
                var zoekDatum = datum.Value.Date;
                query = query.Where(r => r.Datum.HasValue && r.Datum.Value.Date == zoekDatum);
            }

            return await query.OrderBy(r => r.Datum).ThenBy(r => r.TijdSlotId).ToListAsync();
        }

        public async Task<int> GetTotaalGereserveerdPersonenAsync(DateTime datum, int tijdslotId)
        {
            return await _context.Reservaties
                .Where(r => r.Datum == datum && r.TijdSlotId == tijdslotId)
                .SumAsync(r => (int?)r.AantalPersonen) ?? 0;
        }

        public async Task<List<Reservatie>> GetReservatiesByKlantIdAsync(string klantId)
        {
            return await _context.Reservaties
                .Include(r => r.Tijdslot)
                .Where(r => r.KlantId == klantId)
                .OrderByDescending(r => r.Datum)
                .ToListAsync();
        }

        public async Task<List<Reservatie>> GetReservatiesByDatumEnTijdslotAsync(DateTime datum, int tijdslotId)
        {
            return await _context.Reservaties
                .Include(r => r.CustomUser)
                .Include(r => r.Tijdslot)
                .Include(r => r.Tafellijsten)
                    .ThenInclude(tl => tl.Tafel)
                .Where(r => r.Datum == datum.Date && r.TijdSlotId == tijdslotId)
                .OrderBy(r => r.CustomUser.Voornaam)
                     .ThenBy(r => r.CustomUser.Achternaam)
                .ToListAsync();
        }

        public async Task<Reservatie> GetReservatieMetDetailsAsync(int reservatieId)
        {
            return await _context.Reservaties
                .Include(r => r.CustomUser)
                .Include(r => r.Tijdslot)
                .Include(r => r.Tafellijsten)
                    .ThenInclude(tl => tl.Tafel)
                .FirstOrDefaultAsync(r => r.Id == reservatieId);
        }

        public async Task<List<Reservatie>> GetReservatiesZonderTafelAsync(DateTime datum, int tijdslotId)
        {
            return await _context.Reservaties
                .Include(r => r.CustomUser)
                .Include(r => r.Tijdslot)
                .Include(r => r.Tafellijsten)
                .Where(r => r.Datum == datum.Date
                         && r.TijdSlotId == tijdslotId
                         && !r.Tafellijsten.Any())
                .OrderBy(r => r.CustomUser.Voornaam)
                    .ThenBy(r => r.CustomUser.Achternaam)
                .ToListAsync();
        }

        public async Task<List<Reservatie>> GetReservatiesVandaagAsync()
        {
            var vandaag = DateTime.Today;

            return await _context.Reservaties
                .Include(r => r.CustomUser)
                .Include(r => r.Tijdslot)
                .Include(r => r.Tafellijsten)
                    .ThenInclude(tl => tl.Tafel)
                .Where(r => r.Datum == vandaag)
                .OrderBy(r => r.Tijdslot)
                .ThenBy(r => r.CustomUser.Voornaam)
                .ToListAsync();
        }

        public IQueryable<Reservatie> Query()
        {
            return _context.Reservaties;
        }

        public async Task<Reservatie> GetByKlantIdReservatie(string klantId)
        {
            return await _context.Reservaties
     .Where(r => r.KlantId == klantId
              && r.IsAanwezig == true
              && r.Bestaald != true)
     .OrderByDescending(r => r.Datum)
     .FirstOrDefaultAsync();

        }

        public async Task<List<Reservatie>> GetRapportDataAsync(DateTime start, DateTime eind)
        {
            return await _context.Reservaties
                .Include(r => r.Bestellingen)
                    .ThenInclude(b => b.Product)
                        .ThenInclude(p => p.PrijsProducten)
                .Include(r => r.CustomUser)
                .Include(r => r.Review)
                .Where(r => r.Datum >= start && r.Datum <= eind && r.IsAanwezig == true)
                .OrderBy(r => r.Datum)
                .ToListAsync();
        }
    }
}