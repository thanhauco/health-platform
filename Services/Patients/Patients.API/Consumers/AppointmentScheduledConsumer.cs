using MassTransit;
using Appointments.API.IntegrationEvents;

public class AppointmentScheduledConsumer : IConsumer<AppointmentScheduledEvent>
{
    public async Task Consume(ConsumeContext<AppointmentScheduledEvent> context)
    {
        // Update patient history
    }
}