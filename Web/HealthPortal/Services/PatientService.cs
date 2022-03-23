using System.Net.Http.Json;
using HealthPortal.Models;

public class PatientService : IPatientService
{
    private readonly HttpClient _httpClient;

    public PatientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Patient> GetPatientProfile(int id)
    {
        return await _httpClient.GetFromJsonAsync<Patient>($"api/patients/{id}");
    }
}