using Restaurant.Data.Repository;

namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;

        public IMailRepository Mails { get; }
        private IGenericRepository<Land> _landRepository;

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
            Mails = new MailRepository(context);
        }

        public IGenericRepository<Land> LandRepository =>
            _landRepository ??= new GenericRepository<Land>(_context);

        public int Save() => _context.SaveChanges();

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
