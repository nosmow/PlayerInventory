# PlayerInventory

REST API that manages game players' items and currency balances. Admins manage the catalog, grant items and credit or debit currencies; players view their own inventory and consume items.

**Stack:** .NET 10, ASP.NET Core, EF Core, SQL Server, JWT, xUnit.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (10.0.400 or a later 10.0 feature band)
- [Docker](https://www.docker.com/) with Compose
- PowerShell 7 for the commands below

## Getting started

Run everything from the repository root.

1. Create `.env` and set your own SQL Server password in it:

   ```powershell
   Copy-Item .env.example .env
   ```

2. Start SQL Server:

   ```powershell
   docker compose up -d --wait
   ```

3. Set the user secrets. Use the password from `.env` in the connection string, and choose one for the initial admin:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=PlayerInventoryDb;User Id=sa;Password=<your-password>;TrustServerCertificate=True" --project src/PlayerInventory.Api
   dotnet user-secrets set "Seed:AdminPassword" "<admin-password>" --project src/PlayerInventory.Api
   $key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
   dotnet user-secrets set "Jwt:Key" $key --project src/PlayerInventory.Api
   ```

4. Create the database:

   ```powershell
   dotnet tool restore
   dotnet ef database update --project src/PlayerInventory.Infrastructure --startup-project src/PlayerInventory.Api
   ```

5. Run the API:

   ```powershell
   dotnet run --project src/PlayerInventory.Api --launch-profile http
   ```

Open <http://localhost:5155/scalar> to browse and try the endpoints. In Development, the first run creates the `admin` user with the password from `Seed:AdminPassword`.

To authenticate, call `POST /api/v1/auth/login` and send the returned `accessToken` as a Bearer token.

> `docker compose down` keeps the data. `docker compose down -v` deletes it.

## Tests

```powershell
dotnet test
```

The unit tests do not need Docker or a database.

## Project structure

| Project | Responsibility |
|---|---|
| `src/PlayerInventory.Domain` | Entities and business rules |
| `src/PlayerInventory.Application` | Services, DTOs and interfaces |
| `src/PlayerInventory.Infrastructure` | EF Core, repositories, password hashing and JWT creation |
| `src/PlayerInventory.Api` | Controllers, authentication, error handling and OpenAPI |
| `tests/PlayerInventory.UnitTests` | Unit tests for all layers |

## License

[MIT](LICENSE)
