namespace Restaurant.Data.Repository
{
    public interface IReservatieRepository : IGenericRepository<Reservatie>
    {
        Task<int> GetTotaalGereserveerdPersonenAsync(DateTime datum, int tijdslotId);

        Task<List<Reservatie>> GetReservatiesByKlantIdAsync(string klantId);

        IQueryable<Reservatie> Query();

        Task<List<Reservatie>> GetReservatiesByDatumEnTijdslotAsync(DateTime datum, int tijdslotId);

        Task<Reservatie> GetReservatieMetDetailsAsync(int reservatieId);

        Task<List<Reservatie>> GetReservatiesZonderTafelAsync(DateTime datum, int tijdslotId);

        Task<Reservatie> GetByKlantIdReservatie(string klantId);

        Task<List<Reservatie>> GetRapportDataAsync(DateTime start, DateTime eind);
    }
}