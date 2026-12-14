using System.Text.Json.Serialization;

namespace TimeNPlace.Models.Geocoding.Response;

public class Timezone
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("offset_STD")]
    public string OffsetStd { get; set; }

    [JsonPropertyName("offset_DST")]
    public string OffsetDst { get; set; }

    [JsonPropertyName("offset_STD_seconds")]
    public int OffsetStdSeconds { get; set; }

    [JsonPropertyName("offset_DST_seconds")]
    public int OffsetDstSeconds { get; set; }
}