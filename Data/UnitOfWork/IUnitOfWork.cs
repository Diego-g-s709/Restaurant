namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork
    {
        IGenericRepository<Land> LandRepository { get; }

        Task<int> SaveAsync();
    }
}