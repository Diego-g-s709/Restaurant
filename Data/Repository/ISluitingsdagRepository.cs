namespace Restaurant.Data.Repository
{
    public interface ISluitingsdagRepository : IGenericRepository<Sluitingsdag>
    {
        Task<bool> IsGeslotenOpDatum(DateTime datum);
    }
}