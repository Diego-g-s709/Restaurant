namespace Restaurant.Data.Repository
{
    public interface IReservatieRepository : IGenericRepository<Reservatie>
    {
        Task<int> GetTotaalGereserveerdPersonenAsync(DateTime datum, int tijdslotId);

        Task<List<Reservatie>> GetReservatiesByKlantIdAsync(string klantId);
        IQueryable<Reservatie> Query();

    }
}