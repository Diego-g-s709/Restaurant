namespace Restaurant.Data.Repository
{
    public interface ICategorieRepository
    {
        Task<List<CategorieType>> GetAllOrderedAsync();
    }
}
