namespace Restaurant.Data.Repository
{
    public class ReservatieRepository : GenericRepository<Reservatie>, IReservatieRepository
    {
        private readonly RestaurantContext _context;

        public ReservatieRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<int> GetTotaalGereserveerdPersonenAsync(DateTime datum, int tijdslotId)
        {
            return await _context.Reservaties
                .Where(r => r.Datum == datum && r.TijdSlotId == tijdslotId)
                .SumAsync(r => (int?)r.AantalPersonen) ?? 0;
        }
    }
}