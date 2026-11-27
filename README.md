# Nardi Tech — Trade verification lab

A learning and portfolio lab for Francisco Nardi Filho / Nardi Tech. It ingests fictional trade bookings and counterparty confirmations, compares them with explicit tolerances, and records breaks.

This is not production software. It has never been used by a trading desk, a broker, or a client. Counterparties, instruments, and bookings in the sample set are invented. It does not connect to an exchange, a clearing house, or a real market participant.

## What it does

- Book FX spot, FX forward, fixed-income bond, vanilla option, and interest-rate swap trades.
- Receive a counterparty confirmation that names the desk trade reference.
- Compare product, direction, counterparty, underlying, currency, notional, price, trade date, value date, and maturity.
- A field outside tolerance becomes a break. A trade with no confirmation stays unmatched.
- Expose a reconciliation report, match history, and trade lifecycle (`Booked`, `PendingMatch`, `Matched`, `Break`, `Cancelled`, `Settled`).
- Publish `trade-booked`, `confirmation-received`, and `break-detected` events behind `ITradeEventPublisher`.

Confirmations in this lab echo the desk's direction. They are not flipped onto the counterparty's side. When several confirmations share a trade reference, the latest one is the one that is matched. Delivery to the bus is best-effort: there is no transactional outbox.

Default tolerances (overridable in configuration):

| Field | Default |
| --- | --- |
| Price | 0.0001 absolute |
| Notional | 1.00 absolute, or the larger of that and `notional * relative` |
| Trade, value, and maturity dates | 0 days |

Relative notional tolerance is a fraction (`0.01` = 1%), not a percent. The allowed notional gap is the larger of the absolute tolerance and the relative band.

## Architecture

```mermaid
flowchart LR
  desk["React desk"] --> api["ASP.NET Core API"]
  api --> app["Application services"]
  app --> domain["Domain model and matcher"]
  app --> infra["Infrastructure"]
  infra --> sql[("SQL Server")]
  infra --> publisher["ITradeEventPublisher"]
  publisher --> memory["In-memory log"]
  publisher --> bus["Azure Service Bus"]
```

Clean Architecture projects, one solution (`MarketsTradeVerify.sln`):

| Project | Role |
| --- | --- |
| `src/NardiTech.TradeVerify.Domain` | Trades, confirmations, breaks, lifecycle, pure matching rules |
| `src/NardiTech.TradeVerify.Application` | Use cases, FluentValidation, ports |
| `src/NardiTech.TradeVerify.Infrastructure` | EF Core, SQL Server, in-memory and Service Bus publishers |
| `src/NardiTech.TradeVerify.Api` | HTTP API, Swagger, Serilog, health checks |
| `web` | React + TypeScript blotter |

## Tech

- .NET 8, ASP.NET Core, EF Core 8, SQL Server
- FluentValidation, Swashbuckle, Serilog
- Azure.Messaging.ServiceBus, with an in-memory publisher for local runs and tests
- xUnit, Testcontainers for SQL Server
- React 18, TypeScript, Vite, Vitest
- Docker Compose, GitHub Actions

## Run the API and the desk

Prerequisites: .NET 8 SDK, Node.js 22, and Docker if you want SQL Server in a container.

```bash
docker compose up sqlserver
dotnet run --project src/NardiTech.TradeVerify.Api
```

The API listens on `http://localhost:5080`. Swagger is at `http://localhost:5080/swagger`. Liveness is `/health`. Readiness, which checks SQL Server, is `/health/ready`.

In Development the API applies migrations and, when the database is empty, seeds five fictional trades. Two match, two break, and the option has no confirmation yet.

```bash
cd web
npm ci
npm run dev
```

The desk is at `http://localhost:5173` and proxies `/api` to the API.

The local SQL password in `appsettings.json` and `docker-compose.yml` is a development password only: `TradeVerify_Dev_Passw0rd!`.

## Run everything in Docker

```bash
docker compose up --build
```

- Desk: `http://localhost:8088`
- API and Swagger: `http://localhost:5080/swagger`
- SQL Server: `localhost,1433`

The compose file sets `Seed__Enabled=true` and `Messaging__Provider=InMemory`.

## Azure Service Bus emulator

The default compose file does not start the emulator. The publisher interface is implemented by `ServiceBusTradeEventPublisher` when `Messaging:Provider` is `ServiceBus`.

Microsoft documents the emulator here: [Test locally by using the Azure Service Bus emulator](https://learn.microsoft.com/en-us/azure/service-bus-messaging/test-locally-with-service-bus-emulator). The emulator is for development only. This repo includes a queue config and a compose profile that follows that layout:

```bash
docker compose --profile servicebus up emulator-mssql servicebus-emulator
```

`docker/servicebus/Config.json` creates the queues `trade-booked`, `confirmation-received`, and `break-detected`. The emulator health endpoint is `http://localhost:5300/health`. AMQP is on port `5672`.

Point the API at the emulator with:

```text
Messaging__Provider=ServiceBus
Messaging__ConnectionString=Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;
```

`SAS_KEY_VALUE` is the well-known emulator key from Microsoft's documentation, not a secret for a real namespace. If the emulator rejects `Topics: []`, use the queue-and-topic sample from the documentation and keep the three queue names above.

## Tests

```bash
dotnet test MarketsTradeVerify.sln
cd web && npm test && npm run build
```

Integration tests start SQL Server through Testcontainers. Docker has to be running. Unit tests for the matcher and the domain do not.

## API sketch

| Method | Path | Purpose |
| --- | --- | --- |
| `POST` | `/api/trades` | Book a trade |
| `GET` | `/api/trades` | List trades |
| `POST` | `/api/trades/{id}/match` | Match one trade |
| `POST` | `/api/trades/{id}/cancel` | Cancel, unless settled or already cancelled |
| `POST` | `/api/trades/{id}/settle` | Settle a matched trade |
| `POST` | `/api/confirmations` | Receive a confirmation and match when the trade exists |
| `POST` | `/api/reconciliation/run` | Match booked, pending, and break trades |
| `GET` | `/api/reconciliation/report` | Counts by status and product |
| `GET` | `/api/reconciliation/matches` | Recent match results |
| `GET` | `/api/breaks` | Break items, optional `?status=Open` |
| `POST` | `/api/breaks/{id}/resolve` | Mark one open break resolved |

Resolving a break does not change the trade status. A later match does, if the economics then agree.

## Scope, on purpose

- One desk, one database, no authentication.
- No market-data feed, no lifecycle from an exchange, no regulatory reporting.
- No outbox, no retry policy on the bus, no claim that a published event was delivered.
- Sample rows exist so the blotter is not empty in Development. They are fixtures, not a track record.

## License

MIT. See [LICENSE](LICENSE).
