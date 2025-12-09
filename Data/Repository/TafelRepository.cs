namespace Restaurant.Data.Repository
{
    public class TafelRepository : GenericRepository<Tafel>, ITafelRepository
    {
        private readonly RestaurantContext _context;

        public TafelRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Tafel>> GetAlleTafelsAsync()
        {
            return await _context.Tafels
                .Where(t => t.Actief)
                .OrderBy(t => t.TafelNummer)
                .ToListAsync();
        }

        public async Task<List<Tafel>> GetBeschikbareTafelsAsync(DateTime datum, int tijdslotId)
        {
            // Haal alle actieve tafels op
            var alleTafels = await GetAlleTafelsAsync();

            // Haal alle bezette tafel IDs op voor deze datum en tijdslot
            var bezetteTafelIds = await _context.TafelLijsten
                .Include(tl => tl.Reservatie)
                .Where(tl => tl.Reservatie.Datum == datum.Date
                          && tl.Reservatie.TijdSlotId == tijdslotId)
                .Select(tl => tl.TafelId)
                .Distinct()
                .ToListAsync();

            // Filter beschikbare tafels
            var beschikbareTafels = alleTafels
                .Where(t => !bezetteTafelIds.Contains(t.Id))
                .ToList();

            return beschikbareTafels;
        }

        public async Task<bool> IsTafelBeschikbaarAsync(int tafelId, DateTime datum, int tijdslotId)
        {
            var isBezet = await _context.TafelLijsten
                .Include(tl => tl.Reservatie)
                .AnyAsync(tl => tl.TafelId == tafelId
                             && tl.Reservatie.Datum == datum.Date
                             && tl.Reservatie.TijdSlotId == tijdslotId);

            return !isBezet;
        }

        public async Task<List<Tafel>> GetTafelsByReservatieIdAsync(int reservatieId)
        {
            return await _context.TafelLijsten
                .Where(tl => tl.ReservatieId == reservatieId)
                .Include(tl => tl.Tafel)
                .Select(tl => tl.Tafel)
                .OrderBy(t => t.TafelNummer)
                .ToListAsync();
        }

        public async Task<bool> TafelNummerBestaat(string tafelNummer, int? excludeId = null)
        {
            return await _context.Tafels
                .AnyAsync(t =>
                    t.TafelNummer == tafelNummer &&
                    (excludeId == null || t.Id != excludeId));
        }
    }
}