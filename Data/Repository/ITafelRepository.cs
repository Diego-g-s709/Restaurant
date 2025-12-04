namespace Restaurant.Data.Repository
{
    public interface ITafelRepository : IGenericRepository<Tafel>
    {
        Task<List<Tafel>> GetAlleTafelsAsync();

        Task<List<Tafel>> GetBeschikbareTafelsAsync(DateTime datum, int tijdslotId);

        Task<bool> IsTafelBeschikbaarAsync(int tafelId, DateTime datum, int tijdslotId);

        Task<List<Tafel>> GetTafelsByReservatieIdAsync(int reservatieId);

        Task<bool> TafelNummerBestaat(string tafelNummer, int? excludeId = null);

    }
}