using Restaurant.Data.Repository;

namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IMailRepository Mails { get; }
        IGenericRepository<Land> LandRepository { get; }
        IParameterRepository Parameters { get; }
        ISluitingsdagRepository Sluitingsdagen { get; }
        ITijdslotRepository Tijdsloten { get; }
        IReservatieRepository Reservaties { get; }
        ITafelRepository Tafels { get; }
        ITafelLijstRepository TafelLijsten { get; }

        IBestellingenRepository BestellingenRepository { get; }
        IProductRepository ProductRepository { get; }

        ICategorieRepository CategorieRepository { get; }

        IReviewRepository Reviews { get; }

        RestaurantContext GetContext();

        int Save();

        Task<int> SaveAsync();
    }
}