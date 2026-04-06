using Microsoft.Extensions.Configuration;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using UserService.Domain.Interfaces;

namespace UserService.Infrastructure.Services;

public class SmsService : ISmsService
{
    private readonly IConfiguration _config;

    public SmsService(IConfiguration config)
    {
        _config = config;
        TwilioClient.Init(_config["Twilio:AccountSid"], _config["Twilio:AuthToken"]);
    }

    public async Task SendOtpSmsAsync(string phoneNumber, string otp)
    {
        await MessageResource.CreateAsync(
            from: new PhoneNumber(_config["Twilio:FromNumber"]),
            to: new PhoneNumber(phoneNumber),
            body: $"Your ECommerce OTP is: {otp}. Valid for 5 minutes."
        );
    }

    public async Task SendWhatsAppAsync(string phoneNumber, string message)
    {
        await MessageResource.CreateAsync(
            from: new PhoneNumber($"whatsapp:{_config["Twilio:WhatsAppFrom"]}"),
            to: new PhoneNumber($"whatsapp:{phoneNumber}"),
            body: message
        );
    }
}
