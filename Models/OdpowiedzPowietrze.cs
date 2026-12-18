using System.Text.Json.Serialization;

namespace ProjektHAckaton.Models;

// odpowiedź: {"current": {...}, "hourly": {"time": [...], "pm10": [...]}}
public record OdpowiedzPowietrze(
    [property: JsonPropertyName("current")] PowietrzeTeraz Teraz,
    [property: JsonPropertyName("hourly")] PowietrzeGodzinowo? Godzinowo = null);

public record PowietrzeTeraz(
    [property: JsonPropertyName("time")] string? Czas,
    [property: JsonPropertyName("pm10")] double? Pm10,
    [property: JsonPropertyName("pm2_5")] double? Pm25,
    [property: JsonPropertyName("european_aqi")] int? Aqi,
    [property: JsonPropertyName("uv_index")] double? Uv
);

// dwie równoległe listy: czasy i wartości (indeks i = ta sama godzina)
public record PowietrzeGodzinowo(
    [property: JsonPropertyName("time")] List<string>? Czasy,
    [property: JsonPropertyName("pm10")] List<double?>? Pm10
);
