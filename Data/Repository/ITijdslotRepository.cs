namespace Restaurant.Data.Repository
{
    public interface ITijdslotRepository : IGenericRepository<Tijdslot>
    {
        Task<List<Tijdslot>> GetActieveTijdslotenAsync();
    }
}