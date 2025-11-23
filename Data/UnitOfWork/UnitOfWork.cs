
using Restaurant.Data.Repository;

namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;

        private IBestellingenRepository bestellingRepository;
        private IProductRepository productRepository;
        private ICategorieRepository categorieRepository;

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
        }

        public IBestellingenRepository BestellingenRepository
            => bestellingRepository ??= new BestellingenRepository(_context);

        public IProductRepository ProductRepository
            => productRepository ??= new ProductRepository(_context);

        public ICategorieRepository CategorieRepository
            => categorieRepository ??= new CategorieRepository(_context);

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
