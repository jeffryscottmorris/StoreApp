using StoreApp;

// dotnet run              runs every sample
// dotnet run -- <name>    runs one sample
var samples = new Dictionary<string, Func<Task>>
{
    ["owned"] = OwnedTypesSample.RunAsync,
    ["include"] = IncludeSample.RunAsync,
    ["transactions"] = TransactionSample.RunAsync,
    ["concurrency"] = ConcurrencySample.RunAsync,
    ["consistency"] = ConsistencySample.RunAsync,
    ["keys"] = GeneratedKeysSample.RunAsync
};

var name = args.FirstOrDefault();
if (name is not null && !samples.ContainsKey(name))
{
    Console.Error.WriteLine($"Unknown sample '{name}'. Use one of: {string.Join(", ", samples.Keys)}.");
    return 1;
}

// Create the bucket, scope, collections, indexes and sequences if they don't exist.
await using (var context = new StoreContext())
{
    await context.Database.EnsureCreatedAsync();
}

foreach (var (key, runAsync) in samples)
{
    if (name is null || name == key)
    {
        Console.WriteLine($"######## {key} ########");
        Console.WriteLine();
        await runAsync();
    }
}

return 0;
