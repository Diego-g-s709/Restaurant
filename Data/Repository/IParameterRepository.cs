namespace Restaurant.Data.Repository
{
    public interface IParameterRepository : IGenericRepository<Parameter>
    {
        Task<Parameter> GetByNaamAsync(string naam);
    }
}