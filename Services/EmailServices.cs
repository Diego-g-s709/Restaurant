using System.Net.Mail;
using System.Net;

namespace Restaurant.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public bool SendEmail(string to, string subject, string body)
        {
            try
            {
                var smtp = new SmtpClient(_config["EmailSettings:Host"])
                {
                    Port = int.Parse(_config["EmailSettings:Port"]),
                    Credentials = new NetworkCredential(
                        _config["EmailSettings:Username"],
                        _config["EmailSettings:Password"]),
                    EnableSsl = true
                };

                var mail = new MailMessage
                {
                    From = new MailAddress(_config["EmailSettings:From"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mail.To.Add(to);

                smtp.Send(mail);

                Console.WriteLine($"📨 MAIL VERZONDEN naar {to}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ MAIL FAILED: {ex.Message}");
                return false;
            }
        }
    }
}
