# StoreApp: Couchbase EF Core provider 2.0 samples

Small, runnable samples for the new features in version 2.0 of the
[Couchbase EF Core provider](https://github.com/couchbaselabs/couchbase-efcore-provider).

| Sample | Shows | Code |
|---|---|---|
| `owned` | Owned types stored in one document, and queries into them | [OwnedTypesSample.cs](OwnedTypesSample.cs) |
| `include` | `Include`, `ThenInclude`, filtered includes, many-to-many | [IncludeSample.cs](IncludeSample.cs) |
| `transactions` | Multi-document transactions, rollback, savepoints | [TransactionSample.cs](TransactionSample.cs) |
| `concurrency` | Optimistic concurrency with CAS | [ConcurrencySample.cs](ConcurrencySample.cs) |
| `consistency` | `ConsistentWith` and `WithScanConsistency` | [ConsistencySample.cs](ConsistencySample.cs) |
| `keys` | Integer keys generated from a Couchbase sequence | [GeneratedKeysSample.cs](GeneratedKeysSample.cs) |

The model configuration is in [StoreContext.cs](StoreContext.cs).

## Requirements

- .NET 10 SDK
- Couchbase Server with the Data, Query and Index services
- The provider's source, cloned next to this folder. The samples use features that are
  not in the 2.0.0-beta.3 package.

```bash
git clone https://github.com/couchbaselabs/couchbase-efcore-provider
```

```text
Source/
  StoreApp/
  couchbase-efcore-provider/
```

The samples were tested against provider commit `fb9de21` with one fix applied.
Without it, `EnsureCreatedAsync` times out on the second run, because of a query in
`CouchbaseDatabaseCreator.cs`. To apply the fix, change `SELECT 1 FROM` to `SELECT RAW 1 FROM`
in the `ConfirmQueryableAsync` method.

## Run

Set the password for your Couchbase user, then run every sample or just one:

```bash
read -s COUCHBASE_PASSWORD && export COUCHBASE_PASSWORD
dotnet run
dotnet run -- transactions
```

| Variable | Default |
|---|---|
| `COUCHBASE_CONNECTION` | `couchbase://localhost` |
| `COUCHBASE_USERNAME` | `Administrator` |
| `COUCHBASE_PASSWORD` | none, required |

The app creates a bucket named `store` if it doesn't exist. Each sample replaces or
removes only the documents it saves.
