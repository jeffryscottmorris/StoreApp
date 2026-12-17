using Couchbase;
using Couchbase.EntityFrameworkCore;
using Couchbase.EntityFrameworkCore.Extensions;
using Couchbase.Query;
using Microsoft.EntityFrameworkCore;

namespace StoreApp;

// Queries use RequestPlus by default, so the samples always see their own writes.
// ConsistencySample passes NotBounded, which is the provider's own default.
public class StoreContext(QueryScanConsistency scanConsistency = QueryScanConsistency.RequestPlus) : DbContext
{
    public const string BucketName = "store";
    public const string ScopeName = "sales";

    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<StockItem> StockItems { get; set; }
    public DbSet<SupportTicket> SupportTickets { get; set; }

    // Connection details come from environment variables so no password is saved in the code.
    public static ClusterOptions CreateClusterOptions()
        => new ClusterOptions()
            .WithConnectionString(
                Environment.GetEnvironmentVariable("COUCHBASE_CONNECTION") ?? "couchbase://localhost")
            .WithPasswordAuthentication(
                Environment.GetEnvironmentVariable("COUCHBASE_USERNAME") ?? "Administrator",
                Environment.GetEnvironmentVariable("COUCHBASE_PASSWORD")
                    ?? throw new InvalidOperationException("Set COUCHBASE_PASSWORD before running."));

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options
            .UseCouchbase(CreateClusterOptions(), couchbase =>
            {
                couchbase.Bucket = BucketName;
                couchbase.Scope = ScopeName;
                // Needs the "SELECT RAW 1" fix in CouchbaseDatabaseCreator.cs. Without it,
                // EnsureCreatedAsync times out once a collection contains a document.
                couchbase.AutoCreateIndexes = true;
                couchbase.ScanConsistency = scanConsistency;
            })
            .UseCamelCaseNamingConvention();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Owned types: everything is stored in the order's document.
        modelBuilder.Entity<Order>(b =>
        {
            b.ToCouchbaseCollection(this, "orders");
            b.OwnsOne(o => o.ShippingAddress);
            b.OwnsMany(o => o.Lines);
        });

        // Relationships: each entity has its own collection and its own documents.
        modelBuilder.Entity<Product>(b =>
        {
            b.ToCouchbaseCollection(this, "products");
            b.HasMany(p => p.Reviews).WithOne(r => r.Product).HasForeignKey(r => r.ProductId);
            b.HasMany(p => p.Categories).WithMany(c => c.Products).UsingEntity("ProductCategory");
        });
        modelBuilder.Entity<Review>(b =>
        {
            b.ToCouchbaseCollection(this, "reviews");
            b.HasOne(r => r.Reviewer).WithMany().HasForeignKey(r => r.ReviewerId);
        });
        modelBuilder.Entity<Customer>().ToCouchbaseCollection(this, "customers");
        modelBuilder.Entity<Category>().ToCouchbaseCollection(this, "categories");

        modelBuilder.Entity<Payment>().ToCouchbaseCollection(this, "payments");

        // Optimistic concurrency: the document's CAS value is the concurrency token.
        modelBuilder.Entity<StockItem>(b =>
        {
            b.ToCouchbaseCollection(this, "stock");
            b.Property(s => s.Cas).IsConcurrencyToken();
        });

        // Generated keys: an integer key uses a Couchbase sequence without any configuration.
        modelBuilder.Entity<SupportTicket>().ToCouchbaseCollection(this, "tickets");

        // Maps what is left, here the hidden ProductCategory join entity, to a collection.
        modelBuilder.ConfigureToCouchbase(this, true);
    }
}
