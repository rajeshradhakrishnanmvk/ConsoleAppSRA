using System;
using System.Text.Json;

public class JsonProcessor
{
    /// <summary>
    /// Parses the given JSON data and extracts the "orderId" property.
    /// Demonstrates zero-copy JSON parsing with Span<byte>.
    /// </summary>
    /// <param name="buffer">The JSON data buffer.</param>
    /// <returns>OrderId string, or null if not found.</returns>
    public string? ParseDocument(ReadOnlySpan<byte> buffer)
    {
        var reader = new Utf8JsonReader(buffer, isFinalBlock: true, state: default);

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName &&
                reader.ValueTextEquals("orderId"))
            {
                // Move to value token
                if (reader.Read() && reader.TokenType == JsonTokenType.String)
                {
                    return reader.GetString();
                }
            }
        }

        return null;
    }
}
