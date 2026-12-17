namespace StoreApp;

public static class GeneratedKeysSample
{
    public static async Task RunAsync()
    {
        Console.WriteLine("== Integer keys from a Couchbase sequence");

        await using var context = new StoreContext();
        SupportTicket[] tickets =
        [
            new() { Subject = "Where is my order?" },
            new() { Subject = "Wrong item received" },
            new() { Subject = "How do I return this?" }
        ];

        // Add does no I/O. The keys are fetched, in one query, when the context saves.
        context.SupportTickets.AddRange(tickets);
        await context.SaveChangesAsync();

        foreach (var ticket in tickets)
        {
            Console.WriteLine($"-> {ticket.Id}: {ticket.Subject}");
        }
        Console.WriteLine();

        await StoredDocument.PrintAsync("tickets", tickets[0].Id.ToString());

        // Clean up. The sequence keeps counting, so the next run gets new keys.
        context.SupportTickets.RemoveRange(tickets);
        await context.SaveChangesAsync();
    }
}
