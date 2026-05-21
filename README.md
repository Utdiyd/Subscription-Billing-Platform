# Subscription Billing and Invoicing Platform

## Project Setup

1. Install .NET 10 SDK. The project is built with ASP.NET Core Web API using a clean layered architecture.
2. Open `BillingPlatform.slnx` in Visual Studio or use the .NET CLI from the project root.
3. Restore NuGet packages and build the solution.
4. Ensure SQL Server is available and update the connection string in `BillingPlatform.API/appsettings.json`.
5. Run the API project `BillingPlatform.API` to apply migrations, seed data, and start the service.

## Database Configuration

- The default SQL Server connection string is in `BillingPlatform.API/appsettings.json`.
- Default database name: `BI_Platform`.
- Example connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost, 1433;Database=BI_Platform;User Id=sa;Password=MyPassword@123;TrustServerCertificate=True;"
}
```

- The application uses Entity Framework Core with `AppDbContext` in `BillingPlatform.Infrastructure.Persistence`.
- Automatic migrations are applied on startup in `Program.cs` and seed data is created using `DataSeeder.SeedAsync`.

## Example API Usage

1. Admin login

Request:

http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "admin@example.com",
  "password": "your-admin-password"
}


Response:

json
{
  "token": "<JWT Token>",
  "expiresIn": 86400
}


Use the JWT token in subsequent API calls:


Authorization: Bearer <JWT Token>


2. Create a new plan

http POST /api/Plan
Content-Type: application/json
Authorization: Bearer <JWT Token>

{
  "name": "Standard Plan",
  "price": 49.99,
  "currency": "USD",
  "durationInDays": 30,
  "description": "Monthly subscription plan"
}


3. Register a customer

http POST /api/Customer/register
Content-Type: application/json

{
  "name": "Jane Doe",
  "email": "jane.doe@example.com",
  "contact": "+1234567890",
  "password": "CustomerPass123",
  "company": "Acme Corp"
}


4. Create a subscription

http POST /api/Subscription
Content-Type: application/json
Authorization: Bearer <Customer JWT Token>

{
  "customerId": "<customer-id>",
  "planId": "<plan-id>",
  "isAutoRenew": true,
  "autoRenewCycleCount": 1,
  "startDate": "2025-06-01T00:00:00Z"
}


5. Generate an invoice

http POST /api/Invoice/generate
Content-Type: application/json
Authorization: Bearer <JWT Token>

{
  "subscriptionId": "<subscription-id>",
  "billingPeriodStart": "2025-06-01T00:00:00Z",
  "billingPeriodEnd": "2025-07-01T00:00:00Z"
}
