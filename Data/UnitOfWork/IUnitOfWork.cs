using System;
using Restaurant.Data.Repository;
namespace Restaurant.Data.UnitOfWork
{

    public interface IUnitOfWork : IDisposable
    {
        IMailRepository Mails { get; }
        int Save();
    }
}
