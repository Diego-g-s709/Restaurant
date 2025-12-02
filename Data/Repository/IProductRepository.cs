namespace Restaurant.Data.Repository
{
    public interface IProductRepository
    {
        Task<List<Product>> GetMenuProducts(int? typeId);
        Task<Product?> GetProductWithPrices(int productId);
    }
}
