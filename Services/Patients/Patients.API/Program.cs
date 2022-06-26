builder.Services.AddOpenTelemetryTracing(b =>
{
    b.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Patients.API"))
     .AddAspNetCoreInstrumentation()
     .AddHttpClientInstrumentation()
     .AddSqlClientInstrumentation()
     .AddJaegerExporter();
});