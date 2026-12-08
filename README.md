# Bakery Orders API

This is an admin API for my own home bakery. For five years I've tracked my orders by hand in a notes app, with requests arriving through Instagram DMs, Messenger and email. This project brings customers, orders and my weekly baking capacity into one system, so I save time and never accept more orders than I can bake.

I'm building it step by step as a way to learn professional .NET backend practices, so the commit history shows how it grows.

## The problem it solves

Orders arrive through Instagram, Messenger and email. Each order has a pickup date, several cakes, fillings, extras and design notes. The hard part is not baking more than my oven can handle in a week. This API keeps one source of truth for all of it.

## Tech stack

- .NET 10, ASP.NET Core controllers
- Entity Framework Core with SQLite (SQL Server planned)
- MSTest and Moq for tests
- Scalar for interactive API docs (OpenAPI)

## Run it locally

```bash
git clone https://github.com/ssmtdey/bakery-orders.git
cd bakery-orders
dotnet run --project src/Bakery.Api
```

Then open `https://localhost:<port>/scalar` (the port is printed in the terminal) to try the endpoints.

## Design decisions

- **Prices are never sent by the client.** The server looks them up from the menu and copies them onto the order line, so an old order keeps the price that was agreed, even if the menu changes later.
- **Request and response types are separate from database entities** (DTOs), so internal fields never leak and validation rules live in one place.
- **Enums are stored as text in the database**, so queries are readable (`Status = 'Confirmed'`) and don't depend on numbers.
- **Migrations are never deleted.** They are the history of how the database changed.

## Roadmap

- [x] Domain model and database with migrations and seed data
- [x] Menu (size options) and customer endpoints
- [ ] Orders endpoints
- [ ] Business rules service (pickup days, oven capacity, no double booking)
- [ ] Automated tests
- [ ] Docker and CI with GitHub Actions
- [ ] Deployment to Azure with Bicep