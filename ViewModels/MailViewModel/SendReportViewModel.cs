namespace Restaurant.ViewModels.MailViewModel
{
    public class SendReportViewModel
    {
        public string Subject { get; set; } = string.Empty;
        public int TotalSent { get; set; } = 0;
        public int TotalFailed { get; set; } = 0;
        public List<FailedEmail> FailedEmails { get; set; } = new List<FailedEmail>();
    }
}
