using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using TimeNPlace.Components.Map;
using TimeNPlace.Models.Geocoding.DTOs;
using TimeNPlace.Models.Geocoding.Response;

namespace TimeNPlace.Services;

public class GeocodingService(HttpClient http)
{
    private const string _endpointPath = "v1/geocode/search";
    public async Task<List<GeocodingDto>> GetForwardGeocodingResultsAsync(string query, MapContainer.MapCoordinates currentCenter)
    {
        var url = QueryHelpers.AddQueryString(
            http.BaseAddress! + _endpointPath,
            new Dictionary<string, string?>()
            {
                ["text"] = query,
                ["bias"] = "proximity:" + currentCenter.Longitude +  "," + currentCenter.Latitude, // note: lon first!
                ["format"] = "json"
            });

        var json = await http.GetAsync(url);
        
        var response = await json.Content.ReadAsStringAsync();
        var geocodingResponse = JsonSerializer.Deserialize<GeocodingResponse>(response);

        var dtos = new List<GeocodingDto>();

        foreach (var result in geocodingResponse.Results)
        {
            var dto = new GeocodingDto
            {
                Name = result.Name,
                FormattedName = result.Formatted,
                Latitude = result.Lat,
                Longitude = result.Lon
            };
            
            dtos.Add(dto);
        }

        return dtos;
    }
}