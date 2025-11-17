using Microsoft.EntityFrameworkCore;

namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;
        public IParameterRepository Parameters { get; }
        public ISluitingsdagRepository Sluitingsdagen { get; }

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
            Parameters = new ParameterRepository(_context);
            Sluitingsdagen = new SluitingsdagRepository(_context);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}