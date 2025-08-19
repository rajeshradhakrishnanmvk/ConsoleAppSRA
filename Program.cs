
using System.Text.Json;


Console.WriteLine("=== Smart Region Allocator Demo ===\n");

//Console.WriteLine("1) Traditional JSON parsing (GC heavy):");
//TraditionalJsonParsing();

Console.WriteLine("\n2) Region-based JSON parsing (SmartRegion Allocator):");
RegionBasedJsonParsing();

Console.WriteLine("\nDemo finished.");

/// <summary>
/// Traditional parsing using JsonDocument directly.
/// Allocates temporary objects and relies on GC.
/// </summary>
static void TraditionalJsonParsing()
    {
        var json = File.ReadAllText("sample.json");
        using var doc = JsonDocument.Parse(json);
        var orderId = doc.RootElement.GetProperty("orderId").GetString();
        Console.WriteLine($"OrderId: {orderId}");
    }

    /// <summary>
    /// Region-based parsing: buffer rented from pool,
    /// disposed when the region is disposed (O(1) cleanup).
    /// </summary>
    static void RegionBasedJsonParsing()
    {
        using var region = SmartRegionManager.CreateRegion("JsonProcessing");

        // Rent a pooled buffer
        var bufferOwner = region.AllocateBuffer<byte>(4096);
        var buffer = bufferOwner.Memory;

        // Load JSON data directly into buffer
        var jsonData = File.ReadAllBytes("sample.json");
        jsonData.CopyTo(buffer.Span);

        // Parse inside the region
        var processor = region.Create<JsonProcessor>();
        var orderId = processor.ParseDocument(buffer.Span);

        Console.WriteLine($"OrderId: {orderId}");
    }

