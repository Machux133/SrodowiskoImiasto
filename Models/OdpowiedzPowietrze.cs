
using System.Text.Json.Serialization;

namespace ProjektHAckaton.Models;

public class OdpowiedzPowietrze
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("current")]
    public PowietrzeTeraz? Current { get; set; }

    [JsonPropertyName("current_units")]
    public Dictionary<string, string>? CurrentUnits { get; set; }
}
