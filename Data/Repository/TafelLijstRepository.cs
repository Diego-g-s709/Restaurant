namespace Restaurant.Data.Repository
{
    public class TafelLijstRepository : GenericRepository<TafelLijst>, ITafelLijstRepository
    {
        private readonly RestaurantContext _context;

        public TafelLijstRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task WijsTafelsToeAsync(int reservatieId, List<int> tafelIds)
        {
            // Verwijder eerst oude toewijzingen
            await VerwijderTafelToewijzingenAsync(reservatieId);

            // Voeg nieuwe toewijzingen toe
            foreach (var tafelId in tafelIds)
            {
                var tafelLijst = new TafelLijst
                {
                    ReservatieId = reservatieId,
                    TafelId = tafelId
                };
                await AddAsync(tafelLijst);
            }
        }

        public async Task VerwijderTafelToewijzingenAsync(int reservatieId)
        {
            var bestaandeToewijzingen = await _context.TafelLijsten
                .Where(tl => tl.ReservatieId == reservatieId)
                .ToListAsync();

            _context.TafelLijsten.RemoveRange(bestaandeToewijzingen);
        }

        public async Task<List<TafelLijst>> GetTafelToewijzingenByReservatieIdAsync(int reservatieId)
        {
            return await _context.TafelLijsten
                .Include(tl => tl.Tafel)
                .Include(tl => tl.Reservatie)
                .Where(tl => tl.ReservatieId == reservatieId)
                .ToListAsync();
        }

        public async Task<bool> HeeftReservatieTafelsAsync(int reservatieId)
        {
            return await _context.TafelLijsten
                .AnyAsync(tl => tl.ReservatieId == reservatieId);
        }
    }
}