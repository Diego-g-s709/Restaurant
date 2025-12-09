namespace Restaurant.Data.Repository
{
    public interface ITafelLijstRepository : IGenericRepository<TafelLijst>
    {
        Task WijsTafelsToeAsync(int reservatieId, List<int> tafelIds);

        Task VerwijderTafelToewijzingenAsync(int reservatieId);

        Task<List<TafelLijst>> GetTafelToewijzingenByReservatieIdAsync(int reservatieId);

        Task<bool> HeeftReservatieTafelsAsync(int reservatieId);
    }
}