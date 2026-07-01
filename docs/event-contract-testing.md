# Event Contract Testing

Integration events are public APIs between services. Their tests live in `backend/contracts/tests/Ecommerce.Contracts.Tests` and run with the backend solution in CI.

For every event, the suite fixes:

- The RabbitMQ routing name and its version suffix.
- The exact camel-case JSON property set.
- Producer serialization and consumer deserialization compatibility.
- Global uniqueness of routing names.

## Evolution rule

An existing `v1` contract may receive internal implementation changes, but its routing name or JSON shape must not change. A breaking field rename, removal, type change or semantic change requires a new event record and a new `.v2` routing name. Consumers can then migrate explicitly while producers publish both versions during the transition.

Adding a new optional field can be wire-compatible for tolerant consumers, but this project still requires an intentional test update so the change is reviewed as an API decision.

## Run

```powershell
dotnet test backend/contracts/tests/Ecommerce.Contracts.Tests/Ecommerce.Contracts.Tests.csproj --configuration Release
```
