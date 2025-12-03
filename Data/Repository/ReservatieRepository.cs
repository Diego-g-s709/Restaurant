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

        public async Task<List<Reservatie>> GetReservatiesByKlantIdAsync(string klantId)
        {
            return await _context.Reservaties
                .Include(r => r.Tijdslot)
                .Where(r => r.KlantId == klantId)
                .OrderByDescending(r => r.Datum)
                .ToListAsync();
        }
        public IQueryable<Reservatie> Query()
        {
            return _context.Reservaties;
        }

    }
}