using System.Text.Json.Serialization;
using TimeNPlace.Models.Geosearch.Response;

namespace TimeNPlace.Models.Geocoding.Response;

public class GeocodingResponse
{
    [JsonPropertyName("results")]
    public List<GeocodingResult> Results { get; set; }

    [JsonPropertyName("query")]
    public Query Query { get; set; }
}