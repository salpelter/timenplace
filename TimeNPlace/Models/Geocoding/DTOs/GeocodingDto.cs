namespace TimeNPlace.Models.Geocoding.DTOs;

public class GeocodingDto
{
    public string Name { get; set; }
    public string FormattedName { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}