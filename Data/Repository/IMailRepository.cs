using Restaurant.Models;
using System.Collections.Generic;

namespace Restaurant.Data.Repository
{
    public interface IMailRepository
    {
        IEnumerable<Mail> GetAll();
        Mail Get(int id);
        void Add(Mail mail);
        void Update(Mail mail);
        void Delete(int id);
        Task<string> GetTemplateAsync(string templateName);

    }
}
