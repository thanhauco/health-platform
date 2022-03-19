using MassTransit;

public static class MassTransitConfig
{
    public static void Configure(IServiceCollection services, IConfiguration config)
    {
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(config["EventBus:Host"], "/", h =>
                {
                    h.Username(config["EventBus:Username"]);
                    h.Password(config["EventBus:Password"]);
                });
                cfg.ConfigureEndpoints(context);
            });
        });
    }
}