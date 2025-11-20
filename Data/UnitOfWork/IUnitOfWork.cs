namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork
    {
        IGenericRepository<Land> LandRepository { get; }
        IParameterRepository Parameters { get; }
        ISluitingsdagRepository Sluitingsdagen { get; }
        ITijdslotRepository Tijdsloten { get; }
        IReservatieRepository Reservaties { get; }

        Task<int> SaveAsync();
    }
}