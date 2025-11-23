namespace Restaurant.Data.Repository
{
    public class BestellingenRepository : GenericRepository<Bestelling>, IBestellingenRepository
    {

        public BestellingenRepository(RestaurantContext context) : base(context) {}


    }
}
