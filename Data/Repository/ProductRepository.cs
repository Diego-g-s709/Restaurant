namespace Restaurant.Data.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(RestaurantContext context) : base(context)
        {
        }

        public async Task<List<Product>> GetMenuProducts(int? typeId)
        {
            Expression<Func<Product, bool>>? filter = null;

            if (typeId.HasValue)
                filter = p => p.Actief && p.Categorie.TypeId == typeId.Value;
            else
                filter = p => p.Actief;

            var products = await Find(
                filter,
                p => p.Categorie,
                p => p.Categorie.Type,
                p => p.PrijsProducten
            );

            return products.ToList();
        }

        public async Task<Product?> GetProductWithPrices(int productId)
        {
            var products = await Find(
                p => p.Id == productId,
                p => p.PrijsProducten,    // include prices
                p => p.Categorie,
                p => p.Categorie.Type
            );

            return products.FirstOrDefault();
        }


    }
}
