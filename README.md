# .NET 11 Microservices eCommerce Platform

A hands-on, cloud-native **Microservices Architecture** built with **.NET 11**, **Docker**, **Polly**, and **Redis**, demonstrating scalable service-to-service communication, fault tolerance, distributed caching, and containerized deployment.

---

## Architecture Overview

```text
                        ┌────────────────────────────────────┐
                        │       Client / Swagger / Postman   │
                        └─────────────────┬──────────────────┘
                                          │
          ┌───────────────────────────────┼───────────────────────────────┐
          ▼                               ▼                               ▼
┌───────────────────┐           ┌───────────────────┐           ┌───────────────────┐
│ Users Microservice│           │Products Microservice│         │Orders Microservice│
│ (.NET 11 / Dapper)│           │(.NET 11 / EF Core)│◄──HTTP───►│(.NET 11 / MongoDB)│
└─────────┬─────────┘           └─────────┬─────────┘   +Polly  └─────────┬─────────┘
          │                               │                               │
          ▼                               ▼                               ▼
   ┌─────────────┐                 ┌─────────────┐                 ┌─────────────┐
   │ PostgreSQL  │                 │    MySQL    │                 │   MongoDB   │
   └─────────────┘                 └─────────────┘                 └─────────────┘
                                          │
                                          ▼
                                 ┌─────────────────┐
                                 │  Redis Cache    │
                                 └─────────────────┘
```

---

## Implemented Features & Tech Stack

### 1. Microservices & Polyglot Persistence
* **Users Service:** Clean separation of Repository/Service layers using **Dapper** and **PostgreSQL**, **AutoMapper**, **FluentValidation**, and global exception-handling middleware.
* **Products Service:** **Minimal APIs**, **Entity Framework Core**, **MySQL**, **FluentValidation**, and **AutoMapper**.
* **Orders Service:** **MongoDB (NoSQL)** with repository pattern, DTO validation, and inter-service communication.

### 2. Containerization & Orchestration
* **Docker:** Multi-stage `Dockerfile` builds, container networking, and environment-variable-driven connection strings.
* **Docker Compose:** Single-command multi-container orchestration (`users-service`, `products-service`, `orders-service`, databases, and `redis`) with Visual Studio debugging support.

### 3. Inter-Service Communication & Resilience (Polly)
* Typed `HttpClient` services for synchronous service-to-service calls.
* **Fault Tolerance Policies via Polly:**
  * **Wait & Retry** with **Exponential Backoff** for transient failures.
  * **Circuit Breaker** (`Closed → Open → Half-Open`) to isolate unhealthy downstream services.
  * **Timeout & Bulkhead Isolation** to prevent thread-pool starvation.
  * **Fallback** responses for graceful degradation.

### 4. Distributed Caching (Redis)
* **Cache-Aside Pattern** using `IDistributedCache` / StackExchange.Redis in Docker.
* Improved read latency and reduced database load for frequently accessed data, with safe handling when the cache/service is unavailable.