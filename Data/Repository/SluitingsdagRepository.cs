namespace Restaurant.Data.Repository
{
    public class SluitingsdagRepository : GenericRepository<Sluitingsdag>, ISluitingsdagRepository
    {
        private readonly RestaurantContext _context;

        public SluitingsdagRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsGeslotenOpDatum(DateTime datum)
        {
            return await _context.Sluitingsdagen
                .AnyAsync(s => s.Datum == datum.Date);
        }
    }
}