namespace AutomateDatabaseReport.Models
{
    public class EmailSettings
    {

        public string SmtpServer { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SenderEmail { get; set; } = string.Empty;

        // Gmail App Password
        public string SenderPassword { get; set; } = string.Empty;  

        // Enable secure email connection
        public bool EnableSsl { get; set; }
    }
}
