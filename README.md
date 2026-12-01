# Device Polling Worker (reference version)

A .NET 8 worker service that consumes poll messages from a `Channel<T>`, resolves the right
manufacturer connector, reads whatever the device supports, and upserts one `DeviceState` row per device.

## Run it

First time only, create the solution file and add both projects:

```
dotnet new sln -n DevicePolling
dotnet sln add src/DevicePolling.Worker/DevicePolling.Worker.csproj
dotnet sln add tests/DevicePolling.Tests/DevicePolling.Tests.csproj
```

Then:

```
dotnet build
dotnet run --project src/DevicePolling.Worker
dotnet test
```

`dotnet run` polls two sample devices three times each, logs each result (VoltEV fails now and then on
purpose, to show the worker carries on), and exits when the channel is empty.

## How the pieces fit

| Requirement | Where | How |
| --- | --- | --- |
| Capability interfaces, no god interface | `Connectors/Capabilities.cs` | `IDeviceConnector` + one small interface per capability |
| Two stub connectors, different subsets | `AcmeSolarConnector`, `VoltEVConnector` | Solar: power + online. EV: battery + online + switchable. `Task.Delay` simulates latency |
| Factory, enum, no service locator | `Connectors/ConnectorFactory.cs` | Gets `IEnumerable<IDeviceConnector>` injected, builds a dictionary by `Manufacturer` |
| Worker with `Channel<T>` | `Polling/DevicePollingWorker.cs` | `await foreach (... ReadAllAsync(stoppingToken))` |
| Cancellation | everywhere | One token passed through every async call; shutdown is not logged as an error |
| Failures don't crash the worker | `DevicePollingWorker` | try/catch per message: log and continue |
| Upsert, one row per device | `Persistence/DeviceStateRepository.cs` | `DeviceId` is the key; find, then insert or update, then save |
| Missing capability handled gracefully | `Polling/DeviceStateReader.cs` | `connector is IBatteryLevelReader` checks; unsupported = `null` |
| Tests | `tests/DevicePolling.Tests` | Factory, upsert, capability handling, worker keeps going after a failure |

## Design choices worth explaining

- **Null means "not supported"**, not zero: 0% battery and "no battery" are different facts.
- **`IDbContextFactory`**: the worker is a long-lived singleton; a `DbContext` should be short-lived, so each upsert creates its own.
- **`DevicePollProcessor` is separate from the worker loop**, so the business steps can be tested without a channel or host.
- **Bounded channel**: if producers outpace the worker, writers wait instead of using unbounded memory (backpressure).
- **`TimeProvider`**: .NET 8's built-in clock abstraction, so time can be controlled in tests.

## What would change in production

- **Real queue (Service Bus):** complete the message only after a successful upsert; abandon or dead-letter on failure after a max delivery count.
- **Retries:** transient connector failures retried with backoff (e.g. Polly), with a per-manufacturer rate limit.
- **Concurrency:** several consumers in parallel; with a real database, a database-level upsert (Postgres `INSERT ... ON CONFLICT DO UPDATE`) or optimistic concurrency so two polls of the same device can't race.
- **Stale data:** ignore a poll result older than the stored `LastPolledAt`, so out-of-order messages can't overwrite newer state.
