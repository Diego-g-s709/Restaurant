using Restaurant.Data.Repository;

namespace Restaurant.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantContext _context;

        public IMailRepository Mails { get; }

        public UnitOfWork(RestaurantContext context)
        {
            _context = context;
            Mails = new MailRepository(context);
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }

}
