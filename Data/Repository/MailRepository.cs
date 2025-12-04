using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;

namespace Restaurant.Data.Repository
{
    public class MailRepository : IMailRepository
    {
        private readonly RestaurantContext _context;

        public MailRepository(RestaurantContext context)
        {
            _context = context;
        }

        public IEnumerable<Mail> GetAll()
        {
            return _context.Mails.ToList();
        }

        public Mail Get(int id)
        {
            return _context.Mails.FirstOrDefault(m => m.Id == id);
        }

        public void Add(Mail mail)
        {
            _context.Mails.Add(mail);
        }

        public void Update(Mail mail)
        {
            _context.Mails.Update(mail);
        }

        public void Delete(int id)
        {
            var mail = Get(id);
            if (mail != null)
                _context.Mails.Remove(mail);
        }
        public async Task<string> GetTemplateAsync(string templateName)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "Templates", $"{templateName}.html");

            return File.Exists(path) ? await File.ReadAllTextAsync(path) : string.Empty;
        }

    }
}
