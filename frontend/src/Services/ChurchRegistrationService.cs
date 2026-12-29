using System.Net.Http.Json;
using frontend.src.Models.Requests;

namespace frontend.src.Services;

public class ChurchRegistrationService
{
    private readonly HttpClient _httpClient;

    public ChurchRegistrationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> RegisterHeadquartersAsync(
        RegisterHeadquartersRequest request)
    {
        return await _httpClient.PostAsJsonAsync(
            "api/churches/register-headquarters",
            request);
    }
}
