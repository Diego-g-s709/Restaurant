using System.Collections.Generic;
using Restaurant.Models;

namespace Restaurant.Data.Repository
{
    public interface IMailRepository
    {
        Mail? GetByName(string naam);
        Mail? GetById(int id);
        IEnumerable<Mail> GetAll();
        void Add(Mail mail);
        void Update(Mail mail);
        void Save();
    }
}
