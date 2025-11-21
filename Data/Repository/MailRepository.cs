using System.Collections.Generic;
using System.Linq;
using Restaurant.Data;
using Restaurant.Models;

namespace Restaurant.Data.Repository
{
    public class MailRepository : IMailRepository
    {
        private readonly RestaurantContext _context;

        public MailRepository(RestaurantContext context)
        {
            _context = context;
        }

        public Mail? GetByName(string naam) =>
            _context.Mails.FirstOrDefault(m => m.Naam == naam);

        public Mail? GetById(int id) =>
            _context.Mails.Find(id);

        public IEnumerable<Mail> GetAll() =>
            _context.Mails.ToList();

        public void Add(Mail mail)
        {
            _context.Mails.Add(mail);
        }

        public void Update(Mail mail)
        {
            _context.Mails.Update(mail);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
