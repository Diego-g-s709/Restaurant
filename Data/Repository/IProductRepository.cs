namespace Restaurant.Data.Repository
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetMenuProducts(int? typeId);

        Task<Product?> GetProductWithPrices(int productId);

        Task<IEnumerable<Product>> GetAllDrankWithCategorieAsync();

        Task<Product> GetByIdWithDetailsAsync(int id);

        Task<bool> ProductNaamBestaat(string naam, int? excludeId = null);

        Task<bool> HeeftLopendeBestellingen(int productId);

        Task<IEnumerable<Categorie>> GetDrankenCategorieen();

        Task<IEnumerable<Product>> GetAllGerechtenWithCategorieAsync();

        Task<bool> GerechtNaamBestaat(string naam, int? excludeId = null);

        Task<IEnumerable<Categorie>> GetGerechtenCategorieen();
    }
}