# ASP.NET Core Web API – Products Management

A beginner-friendly RESTful Web API built using C# and ASP.NET Core (.NET 10).

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- Visual Studio Code
- Thunder Client
- Git & GitHub

## Features

The API provides basic product management functionality:

- Retrieve all products.
- Retrieve a single product by ID.
- Add a new product.
- Update an existing product.
- Delete a product.

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/products` | Get all products |
| GET | `/products/{id}` | Get a product by ID |
| POST | `/products` | Add a new product |
| PUT | `/products/{id}` | Update a product |
| DELETE | `/products/{id}` | Delete a product |

## Example Product

```json
{
  "id": 1,
  "name": "Laptop",
  "price": 2500
}
```

## HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 OK | Request completed successfully |
| 201 Created | A new product was created |
| 204 No Content | Product deleted successfully |
| 404 Not Found | Product was not found |

## Data Storage

Currently, products are stored in an in-memory `List<Product>`.

This means that changes are not permanently saved and the original data is restored when the application restarts.

Database integration will be added in a future stage.

## Getting Started

### Run the Project

1. Clone the repository.
2. Open the project folder in Visual Studio Code.
3. Open the terminal.
4. Run the following command:

```bash
dotnet run
```

5. Use the local URL displayed in the terminal to send requests.

## Testing

API endpoints were tested using **Thunder Client** in Visual Studio Code.

---
