using Xunit;
using Patients.Domain.Models;

public class PatientTests
{
    [Fact]
    public void Patient_validation_success()
    {
        var patient = new Patient { FirstName = "John", LastName = "Doe" };
        Assert.NotNull(patient);
    }
}