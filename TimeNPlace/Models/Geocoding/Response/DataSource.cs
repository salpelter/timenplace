using System.Text.Json.Serialization;

namespace TimeNPlace.Models.Geocoding.Response;

public class DataSource
{
    [JsonPropertyName("sourcename")]
    public string SourceName { get; set; }

    [JsonPropertyName("attribution")]
    public string Attribution { get; set; }

    [JsonPropertyName("license")]
    public string License { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; }
}