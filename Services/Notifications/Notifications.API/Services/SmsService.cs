using Twilio;
using Twilio.Rest.Api.V2010.Account;

public class SmsService : ISmsService
{
    public async Task SendSmsAsync(string number, string message)
    {
        TwilioClient.Init("AC...", "token");
        await MessageResource.CreateAsync(
            to: new Twilio.Types.PhoneNumber(number),
            from: new Twilio.Types.PhoneNumber("+15555555555"),
            body: message);
    }
}