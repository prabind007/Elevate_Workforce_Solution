using Microsoft.AspNetCore.Identity.UI.Services;

namespace Elevate_Workforce_Solution.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Replace this with SMTP or SendGrid before deploying to production.
            Console.WriteLine($"Email requested for {email}: {subject}");
            return Task.CompletedTask;
        }
    }
}
