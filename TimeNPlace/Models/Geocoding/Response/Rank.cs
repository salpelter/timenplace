using System.Text.Json.Serialization;

namespace TimeNPlace.Models.Geocoding.Response;

public class Rank
{
    [JsonPropertyName("importance")]
    public double Importance { get; set; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; set; }

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("confidence_city_level")]
    public double ConfidenceCityLevel { get; set; }

    [JsonPropertyName("confidence_street_level")]
    public double ConfidenceStreetLevel { get; set; }

    [JsonPropertyName("confidence_building_level")]
    public double ConfidenceBuildingLevel { get; set; }

    [JsonPropertyName("match_type")]
    public string MatchType { get; set; }
}