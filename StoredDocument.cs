using System.Text.Json;
using Couchbase;
using Couchbase.Core.IO.Transcoders;
using Couchbase.KeyValue;

namespace StoreApp;

// Reads documents with the Couchbase SDK to show the JSON exactly as it is stored.
public static class StoredDocument
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    public static async Task PrintAsync(string collectionName, string id)
    {
        await using var cluster = await Cluster.ConnectAsync(StoreContext.CreateClusterOptions());
        var bucket = await cluster.BucketAsync(StoreContext.BucketName);
        var scope = await bucket.ScopeAsync(StoreContext.ScopeName);
        var collection = await scope.CollectionAsync(collectionName);
        using var stored = await collection.GetAsync(id, o => o.Transcoder(new RawJsonTranscoder()));
        using var json = JsonDocument.Parse(stored.ContentAs<string>()!);

        Console.WriteLine($"== Stored document: {collectionName}/{id}");
        Console.WriteLine(JsonSerializer.Serialize(json, Indented));
        Console.WriteLine();
    }
}
