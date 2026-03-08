using System.Net.Http;

namespace Support_System.Services;

public class HttpClientService
{
    public static HttpClientService Service { get; } = new HttpClientService();

    public readonly HttpClient Client;

    private HttpClientService()
    {
        Client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7065/")
        };
    }
}