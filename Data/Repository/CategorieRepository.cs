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
    }
}
