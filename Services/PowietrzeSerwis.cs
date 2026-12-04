
using ProjektHAckaton.Models;
using System.Net.Http.Json;
using ProjektHAckaton.Models;

namespace ProjektHAckaton.Services;

public class PowietrzeSerwis
{
    private readonly HttpClient _httpClient;

    public PowietrzeSerwis()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(
                "https://air-quality-api.open-meteo.com/v1/"),
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public async Task<OdpowiedzPowietrze?> PobierzAsync()
    {
        string adres =
            "air-quality?latitude=50.0647" +
            "&longitude=19.9450" +
            "&current=pm10,pm2_5,european_aqi,uv_index" +
            "&timezone=Europe%2FWarsaw";

        return await _httpClient
            .GetFromJsonAsync<OdpowiedzPowietrze>(adres);
    }
}
