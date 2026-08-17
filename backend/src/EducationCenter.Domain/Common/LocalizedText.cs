using System.Text.Json;

namespace EducationCenter.Domain.Common;

public static class LocalizedText
{
    public static string Create(string tg, string ru, string en) =>
        JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["tg"] = tg,
            ["ru"] = ru,
            ["en"] = en
        });

    public static string? Pick(string? json, string lang)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            if (map is null) return null;
            if (map.TryGetValue(lang, out var value) && !string.IsNullOrWhiteSpace(value)) return value;
            return map.Values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
        }
        catch
        {
            return json;
        }
    }
}
