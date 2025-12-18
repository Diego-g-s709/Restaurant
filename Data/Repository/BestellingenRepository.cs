using Microsoft.EntityFrameworkCore;
using Restaurant.Models;

namespace Restaurant.Data.Repository
{
    public class BestellingenRepository : GenericRepository<Bestelling>, IBestellingenRepository
    {
        private readonly RestaurantContext _context;

        public BestellingenRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bestelling>> GetAllIncludingProductAndStatusAsync()
        {
            return await _context.Bestellingen
                .Include(b => b.Product)
                    .ThenInclude(p => p.Categorie)
                .Include(b => b.Product)
                    .ThenInclude(p => p.PrijsProducten) // 👈 DIT TOEVOEGEN
                .Include(b => b.Status)
                .Include(b => b.Reservatie)
                    .ThenInclude(r => r.CustomUser)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
        }

        public IQueryable<Bestelling> GetAllIncludingProductAndStatusQueryable()
        {
            return _context.Bestellingen
                .Include(b => b.Product)
                    .ThenInclude(p => p.Categorie)
                .Include(b => b.Status)
                .Include(b => b.Reservatie)
                    .ThenInclude(r => r.CustomUser);
        }

        public async Task<IEnumerable<Bestelling>> GetByKlantIdIncludingProductAndStatusAsync(string klantId)
        {
            return await _context.Bestellingen
                .Include(b => b.Product)
                .Include(b => b.Reservatie)
                    .ThenInclude(r => r.CustomUser)
                .Include(b => b.Status)
                .Where(b => b.Reservatie.KlantId == klantId)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
        }
    }
}