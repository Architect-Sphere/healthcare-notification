using System;
using System.IO;
using System.Threading.Tasks;
using Healthcare.Common.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Healthcare.NotificationService.Consumers
{
    public class SendEmailConsumer : IConsumer<SendEmailEvent>
    {
        private readonly ILogger<SendEmailConsumer> _logger;

        public SendEmailConsumer(ILogger<SendEmailConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<SendEmailEvent> context)
        {
            var evt = context.Message;
            
            _logger.LogInformation("================ MOCK EMAIL SENT ================");
            _logger.LogInformation("TO: {ToEmail}", evt.ToEmail);
            _logger.LogInformation("SUBJECT: {Subject}", evt.Subject);
            _logger.LogInformation("BODY: {Body}", evt.Body);
            _logger.LogInformation("=================================================");

            try
            {
                var emailsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "emails");
                if (!Directory.Exists(emailsFolder))
                {
                    Directory.CreateDirectory(emailsFolder);
                }

                var safeEmail = evt.ToEmail.Replace("@", "_").Replace(".", "_");
                var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString().Substring(0, 5)}_{safeEmail}.html";
                var filePath = Path.Combine(emailsFolder, fileName);

                var emailHtml = $@"
<html>
<head>
    <title>{evt.Subject}</title>
    <style>
        body {{ font-family: sans-serif; padding: 20px; color: #333; }}
        .header {{ background: #0f172a; color: white; padding: 15px; border-radius: 8px 8px 0 0; }}
        .content {{ border: 1px solid #e2e8f0; padding: 20px; border-radius: 0 0 8px 8px; background: #fafafa; }}
        .footer {{ font-size: 0.8em; margin-top: 20px; color: #666; }}
    </style>
</head>
<body>
    <div class='header'>
        <h2>Healthcare Platform Notification</h2>
    </div>
    <div class='content'>
        <h3>{evt.Subject}</h3>
        <p>{evt.Body.Replace("\n", "<br/>")}</p>
        <div class='footer'>
            Sent to: {evt.ToEmail} <br/>
            Timestamp: {DateTime.UtcNow}
        </div>
    </div>
</body>
</html>";

                await File.WriteAllTextAsync(filePath, emailHtml);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write mock email file.");
            }
        }
    }
}
