namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;
        private readonly RestaurantContext _context;
        public IParameterRepository Parameters { get; }
        public ISluitingsdagRepository Sluitingsdagen { get; }
        public ITijdslotRepository Tijdsloten { get; private set; }
        public IReservatieRepository Reservaties { get; private set; }

        private IGenericRepository<Land> _landRepository;

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
        }
        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
            Parameters = new ParameterRepository(_context);
            Sluitingsdagen = new SluitingsdagRepository(_context);
            Tijdsloten = new TijdslotRepository(_context);
            Reservaties = new ReservatieRepository(_context);
        }

        public IGenericRepository<Land> LandRepository
        {
            get { return _landRepository ??= new GenericRepository<Land>(_context); }
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}