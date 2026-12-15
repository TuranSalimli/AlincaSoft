namespace AlincaSoftApi.Entities;

/// <summary>Text in the three site languages. Azerbaijani is the fallback.</summary>
public class LocalizedText
{
    public string Az { get; set; } = string.Empty;
    public string En { get; set; } = string.Empty;
    public string Ru { get; set; } = string.Empty;

    public string Get(string? lang)
    {
        var value = lang?.ToLowerInvariant() switch { "en" => En, "ru" => Ru, _ => Az };
        return string.IsNullOrWhiteSpace(value) ? Az : value;
    }

    /// <summary>Copies the (trimmed) values into this instance, which keeps EF change tracking intact.</summary>
    public void CopyFrom(LocalizedText? source)
    {
        Az = source?.Az?.Trim() ?? string.Empty;
        En = source?.En?.Trim() ?? string.Empty;
        Ru = source?.Ru?.Trim() ?? string.Empty;
    }
}

public class LocalizedList
{
    public List<string> Az { get; set; } = [];
    public List<string> En { get; set; } = [];
    public List<string> Ru { get; set; } = [];

    public List<string> Get(string? lang)
    {
        var value = lang?.ToLowerInvariant() switch { "en" => En, "ru" => Ru, _ => Az };
        return value.Count == 0 ? Az : value;
    }
}
