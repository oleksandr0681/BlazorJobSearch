namespace BlazorJobSearch
{
    public class AuthMessageSenderOptions
    {
        public const string SectionName = "Smtp";

        public string Host { get; set; } = "";

        public int Port { get; set; } = 587;

        public bool EnableSsl { get; set; } = true;

        public string User { get; set; } = "";

        public string Password { get; set; } = "";

        public string FromName { get; set; } = "";

        public string FromEmail { get; set; } = "";
    }
}
