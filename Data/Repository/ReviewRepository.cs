using Microsoft.EntityFrameworkCore;
using Restaurant.Models;

namespace Restaurant.Data.Repository
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        private readonly RestaurantContext _context;

        public ReviewRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Review?> GetByTokenAsync(string token)
        {
            return await _context.Reviews
                .Include(r => r.Reservatie)
                .ThenInclude(r => r.CustomUser)
                .FirstOrDefaultAsync(r => r.Token == token);
        }

        public async Task<Review?> GetByReservatieIdAsync(int reservatieId)
        {
            return await _context.Reviews
                .FirstOrDefaultAsync(r => r.ReservatieId == reservatieId);
        }

        public async Task<bool> BestaatVoorReservatieAsync(int reservatieId)
        {
            return await _context.Reviews
                .AnyAsync(r => r.ReservatieId == reservatieId);
        }
    }
}