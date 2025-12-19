using Restaurant.Data.Repository;

using Restaurant.Data.Repository;

namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;

        public IMailRepository Mails { get; }
        public IParameterRepository Parameters { get; }
        public ISluitingsdagRepository Sluitingsdagen { get; }
        public ITijdslotRepository Tijdsloten { get; private set; }
        public IReservatieRepository Reservaties { get; private set; }
        public ITafelRepository Tafels { get; private set; }
        public ITafelLijstRepository TafelLijsten { get; private set; }

        private IGenericRepository<Land> _landRepository;

        private IBestellingenRepository bestellingenRepository;

        private IProductRepository productRepository;

        private ICategorieRepository categorieRepository;

        public IReviewRepository Reviews { get; private set; }

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
            Mails = new MailRepository(context);
            Parameters = new ParameterRepository(_context);
            Sluitingsdagen = new SluitingsdagRepository(_context);
            Tijdsloten = new TijdslotRepository(_context);
            Reservaties = new ReservatieRepository(_context);
            Tafels = new TafelRepository(_context);
            TafelLijsten = new TafelLijstRepository(_context);
            Reviews = new ReviewRepository(context);
        }

        public IGenericRepository<Land> LandRepository =>
            _landRepository ??= new GenericRepository<Land>(_context);

        public IBestellingenRepository BestellingenRepository
            => bestellingenRepository ??= new BestellingenRepository(_context);

        public IProductRepository ProductRepository
            => productRepository ??= new ProductRepository(_context);

        public ICategorieRepository CategorieRepository
            => categorieRepository ??= new CategorieRepository(_context);

        public RestaurantContext GetContext() => _context;

        public int Save() => _context.SaveChanges();

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}