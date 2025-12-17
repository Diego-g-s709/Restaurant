namespace Restaurant.Data.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(RestaurantContext context) : base(context)
        {
        }

        public async Task<List<Product>> GetMenuProducts(int? typeId)
        {
            Expression<Func<Product, bool>>? filter = null;

            if (typeId.HasValue)
                filter = p => p.Actief && p.Categorie.TypeId == typeId.Value;
            else
                filter = p => p.Actief;

            var products = await Find(
                filter,
                p => p.Categorie,
                p => p.Categorie.Type,
                p => p.PrijsProducten
            );

            return products.ToList();
        }

        public async Task<Product?> GetProductWithPrices(int productId)
        {
            var products = await Find(
                p => p.Id == productId,
                p => p.PrijsProducten,    // include prices
                p => p.Categorie,
                p => p.Categorie.Type
            );

            return products.FirstOrDefault();
        }

        public async Task<IEnumerable<Product>> GetAllDrankWithCategorieAsync()
        {
            return await _context.Producten
                .Include(p => p.Categorie)
                    .ThenInclude(c => c.Type)
                .Include(p => p.PrijsProducten)
                   .Where(p => p.Categorie.TypeId == 1)
                .OrderBy(p => p.Categorie.Type.Naam)
                .ThenBy(p => p.Categorie.Naam)
                .ThenBy(p => p.Naam)
                .ToListAsync();
        }

        public async Task<Product> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Producten
                .Include(p => p.Categorie)
                    .ThenInclude(c => c.Type)
                .Include(p => p.PrijsProducten)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> ProductNaamBestaat(string naam, int? excludeId = null)
        {
            var query = _context.Producten
                .Where(p => p.Naam.ToLower() == naam.ToLower());

            if (excludeId.HasValue)
                query = query.Where(p => p.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<bool> HeeftLopendeBestellingen(int productId)
        {
            // Check of er bestellingen zijn die nog niet afgeleverd zijn
            // StatusId < 4 betekent: nog in behandeling
            return await _context.Bestellingen
                .AnyAsync(b => b.ProductId == productId && b.StatusId < 4);
        }

        public async Task<IEnumerable<Categorie>> GetDrankenCategorieen()
        {
            return await _context.Categorien
                .Include(c => c.Type)
                .Where(c => c.Actief && c.TypeId == 1)
                .OrderBy(c => c.Type.Naam)
                .ThenBy(c => c.Naam)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAllGerechtenWithCategorieAsync()
        {
            return await _context.Producten
                .Include(p => p.Categorie)
                    .ThenInclude(c => c.Type)
                .Include(p => p.PrijsProducten)
                .Where(p => p.Categorie.TypeId != 1)
                .OrderBy(p => p.Categorie.Type.Naam)
                .ThenBy(p => p.Categorie.Naam)
                .ThenBy(p => p.Naam)
                .ToListAsync();
        }

        public async Task<bool> GerechtNaamBestaat(string naam, int? excludeId = null)
        {
            var query = _context.Producten
                .Include(p => p.Categorie)
                .Where(p => p.Naam.ToLower() == naam.ToLower()
                         && p.Categorie.TypeId != 1);

            if (excludeId.HasValue)
                query = query.Where(p => p.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Categorie>> GetGerechtenCategorieen()
        {
            return await _context.Categorien
                .Include(c => c.Type)
                .Where(c => c.Actief && c.TypeId != 1)
                .OrderBy(c => c.Type.Naam)
                .ThenBy(c => c.Naam)
                .ToListAsync();
        }
    }
}