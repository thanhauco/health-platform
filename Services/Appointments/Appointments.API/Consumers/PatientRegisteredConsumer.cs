using MassTransit;
using Patients.API.IntegrationEvents;

public class PatientRegisteredConsumer : IConsumer<PatientRegisteredEvent>
{
    private readonly ILogger<PatientRegisteredConsumer> _logger;

    public PatientRegisteredConsumer(ILogger<PatientRegisteredConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PatientRegisteredEvent> context)
    {
        _logger.LogInformation("Patient registered: {PatientId}", context.Message.PatientId);
        // Create local patient record
    }
}