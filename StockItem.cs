using Couchbase.EntityFrameworkCore.Metadata;

namespace StoreApp;

public class StockItem
{
    public string Id { get; set; } = "";
    public int Quantity { get; set; }

    // Filled in by the provider from the document's metadata. Never set it yourself.
    [CouchbaseMeta(CouchbaseMetaField.Cas)]
    public ulong Cas { get; set; }
}
