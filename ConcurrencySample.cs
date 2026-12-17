using Microsoft.EntityFrameworkCore;

namespace StoreApp;

public static class ConcurrencySample
{
    private const string Sku = "KB-100";

    public static async Task RunAsync()
    {
        await ResetStockAsync(quantity: 10);
        Console.WriteLine("== Two buyers update the same stock document");

        // Both buyers read the document, so both hold the same CAS value.
        await using var ada = new StoreContext();
        await using var grace = new StoreContext();
        var adasCopy = await ada.StockItems.SingleAsync(s => s.Id == Sku);
        var gracesCopy = await grace.StockItems.SingleAsync(s => s.Id == Sku);
        Console.WriteLine($"-> Both read a quantity of {adasCopy.Quantity}");

        // Ada saves first. This changes the document's CAS value.
        adasCopy.Quantity -= 1;
        await ada.SaveChangesAsync();
        Console.WriteLine($"-> Ada bought 1, leaving {adasCopy.Quantity}");

        // Grace's copy is now out of date, so her save is rejected instead of overwriting Ada's.
        gracesCopy.Quantity -= 2;
        try
        {
            await grace.SaveChangesAsync();
            Console.WriteLine("-> Grace's save was not rejected, which is not expected");
        }
        catch (DbUpdateConcurrencyException exception)
        {
            Console.WriteLine("-> Grace's save was rejected: DbUpdateConcurrencyException");

            // Load the current values, apply the change again and retry.
            // A real application would repeat this a limited number of times.
            await exception.Entries.Single().ReloadAsync();
            Console.WriteLine($"-> Grace reloaded and now sees {gracesCopy.Quantity}");

            gracesCopy.Quantity -= 2;
            await grace.SaveChangesAsync();
        }

        await using var context = new StoreContext();
        var final = await context.StockItems.SingleAsync(s => s.Id == Sku);
        Console.WriteLine($"-> Final quantity: {final.Quantity} (expected 7)");
        Console.WriteLine();

        await StoredDocument.PrintAsync("stock", Sku);
    }

    private static async Task ResetStockAsync(int quantity)
    {
        await using var context = new StoreContext();
        var item = await context.StockItems.SingleOrDefaultAsync(s => s.Id == Sku);
        if (item is null)
        {
            context.StockItems.Add(new StockItem { Id = Sku, Quantity = quantity });
        }
        else
        {
            item.Quantity = quantity;
        }
        await context.SaveChangesAsync();
    }
}
