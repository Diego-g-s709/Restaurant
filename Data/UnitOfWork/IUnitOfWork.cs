

using Restaurant.Data.Repository;

namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork
    {
        IBestellingenRepository BestellingenRepository { get; }
        IProductRepository ProductRepository { get; }
        ICategorieRepository CategorieRepository { get; }

        public void SaveChanges();

    }
}
