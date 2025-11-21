namespace Restaurant.Data.Repository
{
    public class TijdslotRepository : GenericRepository<Tijdslot>, ITijdslotRepository
    {
        private readonly RestaurantContext _context;

        public TijdslotRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Tijdslot>> GetActieveTijdslotenAsync()
        {
            return await _context.Tijdslots
                .Where(t => t.Actief)
                .OrderBy(t => t.Naam)
                .ToListAsync();
        }
    }
}