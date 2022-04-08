using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class PatientControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public PatientControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_patients_success()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/patients");
        response.EnsureSuccessStatusCode();
    }
}