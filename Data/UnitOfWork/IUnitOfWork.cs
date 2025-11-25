using Restaurant.Data.Repository;


namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IMailRepository Mails { get; }
        IGenericRepository<Land> LandRepository { get; }
        IParameterRepository Parameters { get; }
        ISluitingsdagRepository Sluitingsdagen { get; }
        ITijdslotRepository Tijdsloten { get; }
        IReservatieRepository Reservaties { get; }

        int Save();
        Task<int> SaveAsync();
    }
}