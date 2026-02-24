# Mini Order Book API

## Project Goal

This project is a .NET Web API application that stores and retrieves trading orders.  
It uses Redis cache to improve performance while fetching orders.

---

## Technologies Used

- .NET Web API
- C#
- SQL Server
- Redis
- Entity Framework Core
- async/await

---

## Architecture

The project follows a simple layered architecture:

Controller → Service → Repository → Database

- Controller handles HTTP requests.
- Service contains business logic and Redis caching.
- Repository interacts with SQL database.

---

## Features

### 1. Create Order

Endpoint:
POST /orders

Request Body Example:

{
  "userId": 1,
  "symbol": "AAPL",
  "type": "BUY",
  "price": 150,
  "quantity": 10
}

This will:
- Save order in database
- Clear Redis cache for that symbol

---

### 2. Get Orders By Symbol

Endpoint:
GET /orders/{symbol}

Example:
GET /orders/AAPL

This will return:
- BUY orders sorted by highest price first
- SELL orders sorted by lowest price first

---

## Redis Caching

When fetching orders:

- First it checks Redis
- If data exists → return from cache
- If not → fetch from database
- Then store in Redis with TTL = 30 seconds

Cache key format:
orders:{symbol}

---

## Cache Invalidation

When a new order is created:
- The cache for that symbol is deleted
- This ensures latest data is always returned

---

## Concurrency Test

I have included a Console Application project called ConcurrencyTest.

It:
- Sends 50 parallel POST requests
- Tests if system handles multiple inserts safely
- Uses async/await and HttpClient

To run:
1. Start Web API
2. Run ConcurrencyTest project

---

## How To Run

1. Install SQL Server
2. Install Redis and start server
3. Update connection string in appsettings.json
4. Run the API
5. Test using Swagger or Postman

---

## Notes

- Project is public as required
- All required features are implemented
- Redis caching works with TTL 30 seconds
- Cache invalidation is handled properly
- Concurrency test works without crashes
