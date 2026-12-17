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
- Couchbase Server with the Data, Query and Index services. To run it in Docker, see
  [Start Couchbase in Docker](#start-couchbase-in-docker).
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

## Start Couchbase in Docker

Skip this section if you already have a Couchbase cluster to use.

With [Docker](https://docs.docker.com/get-started/get-docker/) running, start a container:

```bash
docker run -d --name couchbase -p 8091-8096:8091-8096 -p 11210:11210 couchbase
```

Wait about a minute, then set up the cluster:

1. Open http://localhost:8091 and choose **Setup New Cluster**.
2. Enter a cluster name, keep the username `Administrator`, and choose a password. You will
   use this password to run the samples.
3. Accept the terms and choose **Configure Disk, Memory, Services**.
4. Keep **Data**, **Query** and **Index** selected. You can clear the other services to save
   memory.
5. Finish the setup. You don't need to create a bucket, because the app creates it.

To stop the container and start it again later, keeping its data:

```bash
docker stop couchbase
docker start couchbase
```

To remove the container and its data when you are finished:

```bash
docker rm -f -v couchbase
```

This is a single-node cluster for development. It has no replicas, so the `transactions`
sample uses `DurabilityLevel.None`.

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
