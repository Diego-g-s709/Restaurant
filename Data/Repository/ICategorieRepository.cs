namespace Restaurant.Data.Repository
{
    public interface ICategorieRepository : IGenericRepository<Categorie>
    {
        Task<List<CategorieType>> GetAllOrderedAsync();

        Task<IEnumerable<Categorie>> GetAllWithTypeAsync();

        Task<Categorie> GetByIdWithDetailsAsync(int id);

        Task<bool> CategorieNaamBestaat(string naam, int? excludeId = null);

        Task<IEnumerable<CategorieType>> GetActieveTypesAsync();
    }
}