# MarketTest

A REST API for managing clients, built with a layered architecture.

## Tech stack

ASP.NET Core Web API, Entity Framework Core, PostgreSQL

## Architecture

- `MarketTest.WebAPI` – controllers and configuration
- `MarketTest.BLL` – business logic
- `MarketTest.DAL` – data access with EF Core and PostgreSQL

## Run locally

1. Set the PostgreSQL connection string in `MarketTest.WebAPI/appsettings.json`
2. Run the app: `dotnet run --project MarketTest.WebAPI`
