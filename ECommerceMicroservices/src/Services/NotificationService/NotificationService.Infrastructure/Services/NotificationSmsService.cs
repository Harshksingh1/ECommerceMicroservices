using Microsoft.Extensions.Configuration;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace NotificationService.Infrastructure.Services;

public class NotificationSmsService
{
    private readonly IConfiguration _config;

    public NotificationSmsService(IConfiguration config)
    {
        _config = config;
        TwilioClient.Init(config["Twilio:AccountSid"], config["Twilio:AuthToken"]);
    }

    public async Task SendSmsAsync(string phone, string message)
    {
        await MessageResource.CreateAsync(
            from: new PhoneNumber(_config["Twilio:FromNumber"]),
            to: new PhoneNumber(phone),
            body: message
        );
    }

    public async Task SendWhatsAppAsync(string phone, string message)
    {
        await MessageResource.CreateAsync(
            from: new PhoneNumber($"whatsapp:{_config["Twilio:WhatsAppFrom"]}"),
            to: new PhoneNumber($"whatsapp:{phone}"),
            body: message
        );
    }
}
