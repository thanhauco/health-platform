using System.Net.Http.Json;
using HealthPortal.Models;

public class AppointmentService : IAppointmentService
{
    private readonly HttpClient _httpClient;

    public AppointmentService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Appointment>> GetMyAppointments(int patientId)
    {
        return await _httpClient.GetFromJsonAsync<List<Appointment>>($"api/appointments/patient/{patientId}");
    }
}