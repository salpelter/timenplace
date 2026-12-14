using System.Text.Json.Serialization;

namespace TimeNPlace.Models.Geocoding.Response;

public class OtherNames
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("name:ka")]
    public string NameKa { get; set; }

    [JsonPropertyName("name:ru")]
    public string NameRu { get; set; }

    [JsonPropertyName("brand")]
    public string Brand { get; set; }
}