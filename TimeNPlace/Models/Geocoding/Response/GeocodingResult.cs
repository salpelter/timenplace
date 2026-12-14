using System.Text.Json.Serialization;

namespace TimeNPlace.Models.Geocoding.Response;

public class GeocodingResult
{
    [JsonPropertyName("datasource")]
        public DataSource DataSource { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("other_names")]
        public OtherNames OtherNames { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("country_code")]
        public string CountryCode { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("postcode")]
        public string PostCode { get; set; }

        [JsonPropertyName("district")]
        public string District { get; set; }

        [JsonPropertyName("suburb")]
        public string Suburb { get; set; }

        [JsonPropertyName("quarter")]
        public string Quarter { get; set; }

        [JsonPropertyName("street")]
        public string Street { get; set; }

        [JsonPropertyName("housenumber")]
        public string HouseNumber { get; set; }

        [JsonPropertyName("iso3166_2")]
        public string Iso31662 { get; set; }

        [JsonPropertyName("lon")]
        public double Lon { get; set; }

        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("result_type")]
        public string ResultType { get; set; }

        [JsonPropertyName("formatted")]
        public string Formatted { get; set; }

        [JsonPropertyName("address_line1")]
        public string AddressLine1 { get; set; }

        [JsonPropertyName("address_line2")]
        public string AddressLine2 { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("timezone")]
        public Timezone Timezone { get; set; }

        [JsonPropertyName("plus_code")]
        public string PlusCode { get; set; }

        [JsonPropertyName("plus_code_short")]
        public string PlusCodeShort { get; set; }

        [JsonPropertyName("rank")]
        public Rank Rank { get; set; }

        [JsonPropertyName("place_id")]
        public string PlaceId { get; set; }

        [JsonPropertyName("bbox")]
        public BoundingBox BoundingBox { get; set; }
}