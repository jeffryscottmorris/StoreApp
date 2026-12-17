using Microsoft.EntityFrameworkCore;

namespace StoreApp;

public static class OwnedTypesSample
{
    private const string orderId = "order-1001";

    public static async Task RunAsync()
    {
        await using (var context = new StoreContext())
        {
            // Remove the order left by an earlier run, so the sample can be run again.
            var previous = await context.Orders.SingleOrDefaultAsync(o => o.Id == orderId);
            if (previous is not null)
            {
                context.Orders.Remove(previous);
                await context.SaveChangesAsync();
            }
        }

        await using (var context = new StoreContext())
        {
            context.Orders.Add(new Order
            {
                Id = orderId,
                CustomerName = "Ada",
                ShippingAddress = new Address { Street = "12 Main St", City = "Seattle" },
                Lines =
                [
                    new OrderLine { Sku = "KB-100", Quantity = 1 },
                    new OrderLine { Sku = "MS-200", Quantity = 2 }
                ]
            });
            await context.SaveChangesAsync();
        }

        // Query with a new context, so the results come from Couchbase and not the change tracker.
        await using (var context = new StoreContext())
        {
            var seattleOrders = context.Orders.Where(o => o.ShippingAddress.City == "Seattle");
            await PrintAsync("Filter on the owned object", seattleOrders);

            var keyboardOrders = context.Orders.Where(o => o.Lines.Any(l => l.Sku == "KB-100"));
            await PrintAsync("Filter on the owned collection", keyboardOrders);
        }

        await StoredDocument.PrintAsync("orders", orderId);
    }

    private static async Task PrintAsync(string title, IQueryable<Order> query)
    {
        Console.WriteLine($"== {title}");
        Console.WriteLine(query.ToQueryString());
        foreach (var order in await query.ToListAsync())
        {
            Console.WriteLine($"-> {order.Id}: {order.CustomerName}, {order.ShippingAddress.City}, {order.Lines.Count} lines");
        }
        Console.WriteLine();
    }
}
