namespace Restaurant.Data.Repository
{
    public class ParameterRepository : GenericRepository<Parameter>, IParameterRepository
    {
        private readonly RestaurantContext _context;

        public ParameterRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Parameter> GetByNaamAsync(string naam)
        {
            return await _context.Parameters.FirstOrDefaultAsync(p => p.Naam == naam);
        }
    }
}