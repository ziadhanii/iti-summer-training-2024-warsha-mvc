namespace Warsha_MVC.Services
{
    /// <summary>
    /// The Identity UI package used to ship a logging EmailSender; it does not any more,
    /// so the project carries its own. This one only logs the message, which is enough for
    /// the confirmation and password-reset flows in development. Replace the body with a
    /// real SMTP or API call when the site needs to send mail.
    /// </summary>
    public class LoggingEmailSender : IEmailSender
    {
        private readonly ILogger<LoggingEmailSender> _logger;

        public LoggingEmailSender(ILogger<LoggingEmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            _logger.LogInformation("Email to {Email}, subject {Subject}", email, subject);
            return Task.CompletedTask;
        }
    }
}
