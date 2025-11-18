namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork
    {
        IParameterRepository Parameters { get; }
        ISluitingsdagRepository Sluitingsdagen { get; }
        ITijdslotRepository Tijdsloten { get; }
        IReservatieRepository Reservaties { get; }

        Task<int> CompleteAsync();
    }
}