using MassTransit;

using Microsoft.Extensions.Logging;

using MimeKit;

using MovieCaptain.Common.Infrastructure;
using MovieCaptain.Identity.Exchange.Messages;

namespace MovieCaptain.Identity.Infrastructure.Consumers;

public class PasswordRecoveryEmailRequestedConsumer(IEmailProvider emailProvider, ILogger<PasswordRecoveryEmailRequestedConsumer> logger)
    : IConsumer<PasswordRecoveryEmailRequestedMessage>
{
    private readonly IEmailProvider _emailProvider = emailProvider;
    private readonly ILogger<PasswordRecoveryEmailRequestedConsumer> _logger = logger;

    private TextPart GetMessageContent(PasswordRecoveryEmailRequestedMessage message) => new("plain")
    {
        Text =
            $"Hello,\n\nWe have received a request to reset your password. You can reset it using the following token:\n\n{message.ResetToken}\n\nIf you did not request a password reset, please ignore this message.\n\nThank you."
    };

    public async Task Consume(ConsumeContext<PasswordRecoveryEmailRequestedMessage> context)
    {
        PasswordRecoveryEmailRequestedMessage message = context.Message;
        try
        {
           await _emailProvider.SendEmailAsync(
                to: new MailboxAddress("MovieCaptain", message.Email),
                subject: "Password Recovery",
                content: GetMessageContent(message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send password recovery email");
        }
    }
}