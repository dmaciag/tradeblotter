| Trades | Positions | New trade |
|---|---|---|
| ![Trades grid with timestamp, symbol, side, quantity, price and notional value](docs/images/trades.png) | ![Positions grid with symbol, current net position and average cost](docs/images/positions.png) | ![New trade form with symbol, side, quantity and price](docs/images/new-trade.png) |

# Trade Blotter

A trade blotter with live updates. Trades booked in one browser appear in every other open browser, and positions are recalculated as trades are saved.

| Folder | Contents |
|---|---|
| `ui` | Vue 3, TypeScript, AG Grid and Pinia |
| `api` | ASP.NET Core Web API with SignalR |
| `db` | SQL Server table and stored procedures |

## Prerequisites

- Node.js 22.12 or later
- .NET 10 SDK
- SQL Server running locally

## Set up the database (first time only)

Either run the commands below, or run the scripts by hand.

### Option 1: command line

From the root of the repository:

```
sqlcmd -S localhost -E -Q "CREATE DATABASE tradeblotter"
sqlcmd -S localhost -E -d tradeblotter -i db/DDL/tables/TradeRecord.sql
sqlcmd -S localhost -E -d tradeblotter -i db/DDL/stored_procedures/TradeRecordInsert_sp.sql
sqlcmd -S localhost -E -d tradeblotter -i db/DDL/stored_procedures/TradeRecordsGet_sp.sql
sqlcmd -S localhost -E -d tradeblotter -i db/DDL/stored_procedures/TradeRecordsGetAll_sp.sql
```

### Option 2: by hand

In SQL Server Management Studio, create a database called `tradeblotter`. Then run these scripts against it, with the table first:

1. `db/DDL/tables/TradeRecord.sql`
2. The three stored procedures in `db/DDL/stored_procedures`, in any order:
   - `TradeRecordInsert_sp.sql`
   - `TradeRecordsGet_sp.sql`
   - `TradeRecordsGetAll_sp.sql`

### Connection

The API connects to `localhost` with your Windows login. To use a different server, change `TradeBlotterDB` in `api/TradeBlotter.Api/appsettings.json`.

## Start the backend

Start the backend first, using either option. It runs on http://localhost:8175, and Swagger is at http://localhost:8175/swagger.

### Option 1: command line

```
cd api
dotnet run --project TradeBlotter.Api --launch-profile http
```

Press `Ctrl+C` to stop it.

### Option 2: Visual Studio, with the debugger

1. Open `api/TradeBlotter.slnx` in Visual Studio 2026, which .NET 10 requires.
2. Right-click `TradeBlotter.Api` and choose **Set as Startup Project**.
3. Choose the **http** profile in the drop-down next to the Run button. The **https** profile redirects requests, which stops the UI from reaching the API.
4. Press `F5` to start with the debugger, or `Ctrl+F5` to start without it.

To try the debugger, set a breakpoint in `TradeController.SubmitTrade` and book a trade in the UI.

## Start the UI

In a second terminal, from the root of the repository:

```
cd ui
npm install
npm run dev
```

Open http://localhost:5175. `npm install` is only needed the first time, or when the packages change.

## Settings

These are in the `AppConfig` section of `api/TradeBlotter.Api/appsettings.json`.

| Setting | Default | What it does |
|---|---|---|
| `WebSocketReconnectSeconds` | 5 | How long the UI waits before trying to reconnect |
| `DuplicateOrderWarningMinutes` | 5 | How long the UI warns about repeating an order with the same symbol, side and quantity. 0 turns it off |

## Improvements

- **Add Logging.** A true trade blotter and positions manager has tons of logging, info+warn+error to help with production debugging. The logging here is not simple as logging out a statement on every crud/operatoin. It needs to go on a dedicated LOG thread or LOG queue processor as to not block execution on the trade flow. throwing it onto async task doesnt work either, because async tasks don't guarantee that they wont hog the CPU in large quantity. This was a manual - no ai - edit.

- **Store side as a number.** Save it in the database as 1 or 2 instead of text.
- **Add Realized P&L and Break-even columns** to the positions grid. The position service can calculate both from the trades, with no database changes.
- **Add a caching layer** between the database and the UI.

## Notes and questions

- **Note: selling does not change average cost.** It is what we paid for the shares we still hold, so only a new buy changes it. For example, buy 100 at $150 and sell 20 at $250: average cost stays at $150, realized P&L is $2,000 and the break-even price is $125. Lowering the average cost instead would count the profit twice once we show P&L.
- **Question: should selling more than the current position be blocked, or just trigger a warning?** Today it is blocked in both the new trade form and the API. A warning would let a trader go short, and the API check would have to change too.
- **Question: how often should the UI get data from the database?**
- **Question: how should we handle changes made directly in the database?** Live updates only cover trades that go through the API. If someone deletes rows with a query, the grids do not change until the page is refreshed or the live feed reconnects. A cache would also need to find out about the change.
