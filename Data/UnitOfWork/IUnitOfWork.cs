namespace Restaurant.Data.UnitOfWork
{
    public interface IUnitOfWork
    {
        IParameterRepository Parameters { get; }
        ISluitingsdagRepository Sluitingsdagen { get; }

        public void SaveChanges();
    }
}