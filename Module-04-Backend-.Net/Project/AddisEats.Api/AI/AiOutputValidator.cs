using System.Text.Json;

namespace AddisEats.Api.AI;

public static class AiOutputValidator
{
    public static AddisEats.Api.Common.Result<Classification> Parse(
        string output)
    {
        var json = ExtractJson(output);

        if (json is null)
        {
            return AddisEats.Api.Common.Result<Classification>.Fail(
                "AI_UNPARSEABLE",
                "The AI response did not contain valid JSON.",
                502);
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                return AddisEats.Api.Common.Result<Classification>.Fail(
                    "AI_UNPARSEABLE",
                    "The AI response must be a JSON object.",
                    502);
            }

            var categoryText = ReadString(root, "category");
            var category = ComplaintCategory.Other;

            if (!string.IsNullOrWhiteSpace(categoryText) &&
                Enum.TryParse<ComplaintCategory>(
                    categoryText,
                    ignoreCase: true,
                    out var parsedCategory) &&
                Enum.IsDefined(parsedCategory))
            {
                category = parsedCategory;
            }

            var confidence = ReadConfidence(root);

            return AddisEats.Api.Common.Result<Classification>.Ok(
                new Classification(category, confidence));
        }
        catch (JsonException)
        {
            return AddisEats.Api.Common.Result<Classification>.Fail(
                "AI_UNPARSEABLE",
                "The AI response could not be parsed as JSON.",
                502);
        }
    }

    private static string? ExtractJson(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
            return null;

        var firstBrace = output.IndexOf('{');
        var lastBrace = output.LastIndexOf('}');

        if (firstBrace < 0 || lastBrace <= firstBrace)
            return null;

        return output.Substring(
            firstBrace,
            lastBrace - firstBrace + 1);
    }

    private static string? ReadString(
        JsonElement root,
        string propertyName)
    {
        foreach (var property in root.EnumerateObject())
        {
            if (string.Equals(
                property.Name,
                propertyName,
                StringComparison.OrdinalIgnoreCase))
            {
                return property.Value.ValueKind == JsonValueKind.String
                    ? property.Value.GetString()
                    : null;
            }
        }

        return null;
    }

    private static double ReadConfidence(JsonElement root)
    {
        foreach (var property in root.EnumerateObject())
        {
            if (!string.Equals(
                property.Name,
                "confidence",
                StringComparison.OrdinalIgnoreCase))
                continue;

            if (property.Value.ValueKind == JsonValueKind.Number &&
                property.Value.TryGetDouble(out var value) &&
                double.IsFinite(value))
            {
                return Math.Clamp(value, 0.0, 1.0);
            }
        }

        return 0.0;
    }
}
