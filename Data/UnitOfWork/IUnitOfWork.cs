using Restaurant.Data.Repository;

namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IMailRepository Mails { get; }
        IGenericRepository<Land> LandRepository { get; }

        int Save();
        Task<int> SaveAsync();
    }
}
