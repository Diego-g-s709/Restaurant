namespace Restaurant.Data.Repository
{
    public interface IBestellingenRepository : IGenericRepository<Bestelling>
    {
        Task<IEnumerable<Bestelling>> GetAllIncludingProductAndStatusAsync();

        IQueryable<Bestelling> GetAllIncludingProductAndStatusQueryable();

        Task<IEnumerable<Bestelling>> GetByKlantIdIncludingProductAndStatusAsync(string klantId);
    }
}