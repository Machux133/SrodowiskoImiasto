using System.Globalization;
using System.Net.Http.Json;
using ProjektHAckaton.Models;

namespace ProjektHAckaton.Services;

public class PowietrzeSerwis
{
    public const double KrakowLat = 50.06;
    public const double KrakowLon = 19.94;

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://air-quality-api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzPowietrze?> PobierzAsync(double lat = KrakowLat, double lon = KrakowLon)
    {
        var ic = CultureInfo.InvariantCulture;
        return _http.GetFromJsonAsync<OdpowiedzPowietrze>(
            $"v1/air-quality?latitude={lat.ToString(ic)}&longitude={lon.ToString(ic)}" +
            "&current=pm10,pm2_5,european_aqi,uv_index&hourly=pm10&forecast_days=2&timezone=auto");
    }
}
