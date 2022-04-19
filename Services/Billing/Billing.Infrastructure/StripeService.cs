using Stripe;

public class StripeService : IPaymentGateway
{
    public StripeService(string apiKey)
    {
        StripeConfiguration.ApiKey = apiKey;
    }

    public async Task<string> ProcessPayment(decimal amount, string currency, string source)
    {
        var options = new ChargeCreateOptions
        {
            Amount = (long)(amount * 100),
            Currency = currency,
            Source = source,
            Description = "Medical Service Charge"
        };
        var service = new ChargeService();
        var charge = await service.CreateAsync(options);
        return charge.Id;
    }
}