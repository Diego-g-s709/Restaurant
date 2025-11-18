namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;

        private IGenericRepository<Land> _landRepository;

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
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