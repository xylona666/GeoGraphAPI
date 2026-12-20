# 🌍 GeoGraphAPI

[![ci](https://github.com/xylona666/GeoGraphAPI/actions/workflows/ci.yml/badge.svg)](https://github.com/xylona666/GeoGraphAPI/actions/workflows/ci.yml)

A REST API in **C# / ASP.NET Core**, deployed on **Azure App Service**, that finds the shortest land route from the USA to any country in North and Central America, crossing one border at a time (breadth-first search over a border graph).

## Try it
```bash
curl https://geograph-c9bpd6ewhbf5b6d5.canadacentral-01.azurewebsites.net/PAN
```
```json
{ "destination": "PAN", "route": ["USA", "MEX", "GTM", "HND", "NIC", "CRI", "PAN"] }
```

| Request | Response |
|---|---|
| `GET /{code}` or `GET /countries/{code}` | `200` with the route |
| code is not 3 letters | `400 { "code": "INVALID_CODE", "message": … }` |
| unknown or unreachable country | `404 { "code": "NOT_FOUND", "message": … }` |

## Design
```
HTTP ─► CountriesController ─► IRouteService (BFS) ─► IGraph (border adjacency list)
        validation, status codes   shortest path           in-memory data
```
- **Layers behind interfaces** — the controller only knows `IRouteService` and the service only knows `IGraph`, so each layer can be tested or swapped on its own (wired with ASP.NET dependency injection).
- **BFS** returns the route with the fewest border crossings in O(V + E).
- **In-memory graph, on purpose** — the border data is small and fixed, so a database would only add latency. If borders became editable, the graph would move to Azure SQL or Cosmos DB behind the same `IGraph` interface, with a cache in front.
- **Input normalisation** — codes are trimmed and upper-cased, so `pan` and ` PAN ` both work.

## Tests
xUnit tests cover known routes (PAN, BLZ), the same-country case (USA → USA) and invalid codes. GitHub Actions runs them on every push.
```bash
dotnet test CountryRouteApi.Tests
```

## Run locally
```bash
cd CountryRouteApi && dotnet run
```

## Tech stack
C# · .NET 10 · ASP.NET Core Web API · xUnit · Azure App Service · GitHub Actions
