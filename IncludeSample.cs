using Microsoft.EntityFrameworkCore;

namespace StoreApp;

public static class IncludeSample
{
    private const string ProductId = "product-kb-100";

    public static async Task RunAsync()
    {
        await RemovePreviousRunAsync();
        await SaveAsync();

        // Each query uses a new context, so the results come from Couchbase and not the change tracker.
        await using (var context = new StoreContext())
        {
            var query = context.Products
                .Include(p => p.Reviews)
                    .ThenInclude(r => r.Reviewer)
                .Where(p => p.Id == ProductId);

            PrintSql("Include and ThenInclude", query);
            var product = await query.SingleAsync();
            PrintReviews(product);
        }

        await using (var context = new StoreContext())
        {
            var query = context.Products
                .Include(p => p.Reviews.Where(r => r.Rating >= 4))
                    .ThenInclude(r => r.Reviewer)
                .Where(p => p.Id == ProductId);

            PrintSql("Filtered Include", query);
            var product = await query.SingleAsync();
            PrintReviews(product);
        }

        await using (var context = new StoreContext())
        {
            var query = context.Products
                .Include(p => p.Categories)
                .Where(p => p.Id == ProductId);

            PrintSql("Many-to-many Include", query);
            var product = await query.SingleAsync();
            Console.WriteLine($"-> {product.Name}: {string.Join(", ", product.Categories.Select(c => c.Name).Order())}");
            Console.WriteLine();
        }

        await StoredDocument.PrintAsync("products", ProductId);
        await StoredDocument.PrintAsync("reviews", "review-1");
    }

    private static async Task SaveAsync()
    {
        await using var context = new StoreContext();

        var ada = new Customer { Id = "customer-ada", Name = "Ada" };
        var grace = new Customer { Id = "customer-grace", Name = "Grace" };

        context.Products.Add(new Product
        {
            Id = ProductId,
            Name = "Mechanical keyboard",
            Reviews =
            [
                new Review { Id = "review-1", Rating = 5, Comment = "Great to type on", Reviewer = ada },
                new Review { Id = "review-2", Rating = 2, Comment = "Too loud", Reviewer = grace }
            ],
            Categories =
            [
                new Category { Id = "category-accessories", Name = "Accessories" },
                new Category { Id = "category-office", Name = "Office" }
            ]
        });

        await context.SaveChangesAsync();
    }

    // Removes only the documents this sample saves, so it can be run again.
    private static async Task RemovePreviousRunAsync()
    {
        await using var context = new StoreContext();

        // Removing the product also removes its loaded reviews and its links to categories.
        var product = await context.Products
            .Include(p => p.Reviews)
            .Include(p => p.Categories)
            .SingleOrDefaultAsync(p => p.Id == ProductId);
        if (product is not null)
        {
            context.Products.Remove(product);
        }

        foreach (var id in new[] { "customer-ada", "customer-grace" })
        {
            if (await context.Customers.FindAsync(id) is { } customer)
            {
                context.Customers.Remove(customer);
            }
        }

        foreach (var id in new[] { "category-accessories", "category-office" })
        {
            if (await context.Categories.FindAsync(id) is { } category)
            {
                context.Categories.Remove(category);
            }
        }

        await context.SaveChangesAsync();
    }

    private static void PrintSql(string title, IQueryable<Product> query)
    {
        Console.WriteLine($"== {title}");
        Console.WriteLine(query.ToQueryString());
    }

    private static void PrintReviews(Product product)
    {
        Console.WriteLine($"-> {product.Name}: {product.Reviews.Count} review(s)");
        foreach (var review in product.Reviews.OrderBy(r => r.Id))
        {
            Console.WriteLine($"   {review.Rating}/5 from {review.Reviewer.Name}: {review.Comment}");
        }
        Console.WriteLine();
    }
}
