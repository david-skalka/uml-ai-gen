namespace UmlAiGen.Services;

public static class ApiConfig
{
    public static Uri BaseAddress { get; set; } = new("http://127.0.0.1:5000/");

    public static HttpClient CreateHttpClient(HttpMessageHandler? handler = null)
    {
        return new HttpClient(handler ?? new HttpClientHandler())
        {
            BaseAddress = BaseAddress,
            Timeout = TimeSpan.FromSeconds(30)
        };
    }
}