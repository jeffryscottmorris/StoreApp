using Couchbase.EntityFrameworkCore.Extensions;
using Couchbase.Query;
using Microsoft.EntityFrameworkCore;

namespace StoreApp;

public static class ConsistencySample
{
    private const string CustomerId = "customer-margaret";

    public static async Task RunAsync()
    {
        await RemovePreviousRunAsync();

        // NotBounded is the provider's default: fast, but a query may miss a very recent write.
        await using var context = new StoreContext(QueryScanConsistency.NotBounded);
        context.Customers.Add(new Customer { Id = CustomerId, Name = "Margaret" });
        await context.SaveChangesAsync();

        // The context records every document it writes.
        var myWrites = context.Database.GetMutationState();

        Console.WriteLine("== ConsistentWith: wait only for the writes this context made");
        var afterMyWrites = await context.Customers
            .AsNoTracking()
            .ConsistentWith(myWrites)
            .Where(c => c.Name == "Margaret")
            .ToListAsync();
        Console.WriteLine($"-> Found {afterMyWrites.Count} (expected 1)");
        Console.WriteLine();

        Console.WriteLine("== WithScanConsistency: wait for every write made before this query, by anyone");
        var afterAllWrites = await context.Customers
            .AsNoTracking()
            .WithScanConsistency(QueryScanConsistency.RequestPlus)
            .Where(c => c.Name == "Margaret")
            .ToListAsync();
        Console.WriteLine($"-> Found {afterAllWrites.Count} (expected 1)");
        Console.WriteLine();
    }

    private static async Task RemovePreviousRunAsync()
    {
        await using var context = new StoreContext();
        var previous = await context.Customers.SingleOrDefaultAsync(c => c.Id == CustomerId);
        if (previous is not null)
        {
            context.Customers.Remove(previous);
            await context.SaveChangesAsync();
        }
    }
}
