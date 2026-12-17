using Couchbase.EntityFrameworkCore.Extensions;
using Couchbase.KeyValue;
using Microsoft.EntityFrameworkCore;

namespace StoreApp;

public static class TransactionSample
{
    // None suits a single-node development cluster, which has no replicas.
    // In production, use DurabilityLevel.Majority or stronger.
    private const DurabilityLevel Durability = DurabilityLevel.None;

    public static async Task RunAsync()
    {
        await RemovePreviousRunAsync();

        Console.WriteLine("== Commit an order and its payment together");
        await using (var context = new StoreContext())
        {
            await using var transaction = await context.Database.BeginCouchbaseTransactionAsync(Durability);

            context.Orders.Add(CreateOrder("order-2001"));
            context.Payments.Add(new Payment { Id = "payment-2001", OrderId = "order-2001", AmountInCents = 4500 });
            await context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        await PrintAsync();

        Console.WriteLine("== Roll back: neither document is saved");
        await using (var context = new StoreContext())
        {
            await using var transaction = await context.Database.BeginCouchbaseTransactionAsync(Durability);

            context.Orders.Add(CreateOrder("order-2002"));
            context.Payments.Add(new Payment { Id = "payment-2002", OrderId = "order-2002", AmountInCents = 4500 });
            await context.SaveChangesAsync();

            await transaction.RollbackAsync();
        }
        await PrintAsync();

        Console.WriteLine("== Savepoint: keep the order and payment, drop the free gift");
        await using (var context = new StoreContext())
        {
            await using var transaction = await context.Database.BeginCouchbaseTransactionAsync(Durability);

            context.Orders.Add(CreateOrder("order-2003"));
            context.Payments.Add(new Payment { Id = "payment-2003", OrderId = "order-2003", AmountInCents = 4500 });
            await context.SaveChangesAsync();

            await transaction.CreateSavepointAsync("before_gift");

            context.Orders.Add(CreateOrder("order-2003-gift"));
            await context.SaveChangesAsync();

            await transaction.RollbackToSavepointAsync("before_gift");    // drops only the gift
            await transaction.CommitAsync();                              // saves the order and payment
        }
        await PrintAsync();
    }

    private static Order CreateOrder(string id) => new()
    {
        Id = id,
        CustomerName = "Grace",
        ShippingAddress = new Address { Street = "8 Pine Ave", City = "Portland" },
        Lines = [new OrderLine { Sku = "MN-300", Quantity = 1 }]
    };

    private static async Task PrintAsync()
    {
        await using var context = new StoreContext();
        var orders = await context.Orders
            .Where(o => o.Id.StartsWith("order-200")).OrderBy(o => o.Id).ToListAsync();
        var payments = await context.Payments
            .Where(p => p.Id.StartsWith("payment-200")).OrderBy(p => p.Id).ToListAsync();

        Console.WriteLine($"-> Orders:   {string.Join(", ", orders.Select(o => o.Id))}");
        Console.WriteLine($"-> Payments: {string.Join(", ", payments.Select(p => p.Id))}");
        Console.WriteLine();
    }

    // Removes only the documents this sample saves, so it can be run again.
    private static async Task RemovePreviousRunAsync()
    {
        await using var context = new StoreContext();
        context.Orders.RemoveRange(await context.Orders.Where(o => o.Id.StartsWith("order-200")).ToListAsync());
        context.Payments.RemoveRange(await context.Payments.Where(p => p.Id.StartsWith("payment-200")).ToListAsync());
        await context.SaveChangesAsync();
    }
}
