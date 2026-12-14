namespace TimeNPlace.Exceptions;

public class WikimediaApiException(string code, string info) : Exception($"Wikimedia API error '{code}': {info}")
{
    public string Code { get; } = code;
    public string Info { get; } = info;
}