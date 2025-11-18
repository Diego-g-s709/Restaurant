using Microsoft.EntityFrameworkCore;

namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;
        public IParameterRepository Parameters { get; }
        public ISluitingsdagRepository Sluitingsdagen { get; }
        public ITijdslotRepository Tijdsloten { get; private set; }
        public IReservatieRepository Reservaties { get; private set; }

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
            Parameters = new ParameterRepository(_context);
            Sluitingsdagen = new SluitingsdagRepository(_context);
            Tijdsloten = new TijdslotRepository(_context);
            Reservaties = new ReservatieRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}