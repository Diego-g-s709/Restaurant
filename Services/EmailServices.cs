using System.Net.Mail;
using System.Net;
using Restaurant.ViewModels.MailViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;



namespace Restaurant.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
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
            // NIEUW: Bulk verzending met rapport
            public async Task<SendReportViewModel> SendBulkEmailAsync(List<string> emails, string subject, string body)
            {
                var report = new SendReportViewModel { Subject = subject };

                foreach (var email in emails)
                {
                    try
                    {
                        if (SendEmail(email, subject, body))
                        {
                            report.TotalSent++;
                            _logger.LogInformation($"✅ Email verzonden naar: {email}");
                        }
                        else
                        {
                            report.TotalFailed++;
                            report.FailedEmails.Add(new FailedEmail
                            {
                                Email = email,
                                Error = "Verzending mislukt"
                            });
                            _logger.LogWarning($"❌ Email gefaald voor: {email}");
                        }
                    }
                    catch (Exception ex)
                    {
                        report.TotalFailed++;
                        report.FailedEmails.Add(new FailedEmail
                        {
                            Email = email,
                            Error = ex.Message
                        });
                        _logger.LogError(ex, $"❌ Fout bij verzenden naar: {email}");
                    }

                    // Kleine delay om spam te voorkomen
                    await Task.Delay(100);
                }

                return report;
            }
        }
    }
