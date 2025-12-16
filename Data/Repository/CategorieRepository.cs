namespace Restaurant.Data.Repository
{
    public class CategorieRepository : GenericRepository<Categorie>, ICategorieRepository
    {
        public CategorieRepository(RestaurantContext context) : base(context)
        {
        }

        public Task<List<CategorieType>> GetAllOrderedAsync()
        {
            return _context.Types
                .OrderBy(t => t.Naam)
                .ToListAsync();
        }

        public async Task<IEnumerable<Categorie>> GetAllWithTypeAsync()
        {
            return await _context.Categorien
                .Include(c => c.Type)
                .Include(c => c.Producten)
                .OrderBy(c => c.Type.Naam)
                .ThenBy(c => c.Naam)
                .ToListAsync();
        }

        public async Task<Categorie> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Categorien
                .Include(c => c.Type)
                .Include(c => c.Producten)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> CategorieNaamBestaat(string naam, int? excludeId = null)
        {
            var query = _context.Categorien
                .Where(c => c.Naam.ToLower() == naam.ToLower());

            if (excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<CategorieType>> GetActieveTypesAsync()
        {
            return await _context.Types
                .Where(t => t.Actief)
                .OrderBy(t => t.Naam)
                .ToListAsync();
        }
    }
}