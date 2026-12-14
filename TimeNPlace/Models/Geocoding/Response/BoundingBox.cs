using System.Text.Json.Serialization;

namespace TimeNPlace.Models.Geocoding.Response;

public class BoundingBox
{
    [JsonPropertyName("lon1")]
    public double Lon1 { get; set; }

    [JsonPropertyName("lat1")]
    public double Lat1 { get; set; }

    [JsonPropertyName("lon2")]
    public double Lon2 { get; set; }

    [JsonPropertyName("lat2")]
    public double Lat2 { get; set; }
}