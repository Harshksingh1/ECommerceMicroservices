namespace UserService.Domain.Interfaces;

public interface ISmsService
{
    Task SendOtpSmsAsync(string phoneNumber, string otp);
    Task SendWhatsAppAsync(string phoneNumber, string message);
}
