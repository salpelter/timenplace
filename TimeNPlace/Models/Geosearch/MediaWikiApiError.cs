using System.Text.Json.Serialization;

namespace TimeNPlace.Models.Geosearch;

public class MediaWikiApiError
{
    [JsonPropertyName("code")]
    public string Code { get; set; }

    [JsonPropertyName("info")]
    public string Info { get; set; }
}