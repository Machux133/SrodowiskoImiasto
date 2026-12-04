namespace ProjektHAckaton.Services;

public class PowietrzeSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://air-quality-api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    // » A3: PobierzAsync() zwracające OdpowiedzPowietrze? przez GetFromJsonAsync
}
