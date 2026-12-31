# .NET 11 Microservices eCommerce Platform

A hands-on, cloud-native **Microservices Architecture** built with **.NET 11**, **Ocelot API Gateway**, **Docker**, **Polly**, and **Redis**, demonstrating centralized routing, scalable service-to-service communication, fault tolerance, and distributed caching.

---

## Architecture Overview

```text
                        ┌────────────────────────────────────┐
                        │       Client / Swagger / Postman   │
                        └─────────────────┬──────────────────┘
                                          │
                                          ▼
                        ┌────────────────────────────────────┐
                        │     API Gateway (Ocelot + Polly)   │
                        │ Routing • Rate Limiting • Caching  │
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

### 1. API Gateway (Ocelot)
* **Single Entry Point:** Centralized request routing (`ocelot.json`) across `Users`, `Products`, and `Orders` microservices inside Docker Compose.
* **Resilience & Traffic Control:** Integrated **Polly** QoS policies, **Rate Limiting** to protect downstream services from traffic spikes, and **Response Caching**.

### 2. Microservices & Polyglot Persistence
* **Users Service:** Clean separation of Repository/Service layers using **Dapper** and **PostgreSQL**, **AutoMapper**, **FluentValidation**, and global exception-handling middleware.
* **Products Service:** **Minimal APIs**, **Entity Framework Core**, **MySQL**, **FluentValidation**, and **AutoMapper**.
* **Orders Service:** **MongoDB (NoSQL)** with repository pattern, DTO validation, and inter-service communication.

### 3. Containerization & Orchestration
* **Docker:** Multi-stage `Dockerfile` builds, container networking, and environment-variable-driven connection strings.
* **Docker Compose:** Single-command multi-container orchestration (`api-gateway`, `users-service`, `products-service`, `orders-service`, databases, and `redis`) with Visual Studio debugging support.

### 4. Inter-Service Communication & Resilience (Polly)
* Typed `HttpClient` services for synchronous service-to-service calls.
* **Fault Tolerance Policies via Polly:**
  * **Wait & Retry** with **Exponential Backoff** for transient failures.
  * **Circuit Breaker** (`Closed → Open → Half-Open`) to isolate unhealthy downstream services.
  * **Timeout & Bulkhead Isolation** to prevent thread-pool starvation.
  * **Fallback** responses for graceful degradation.

### 5. Distributed Caching (Redis)
* **Cache-Aside Pattern** using `IDistributedCache` / StackExchange.Redis in Docker.
* Improved read latency and reduced database load for frequently accessed data, with safe handling when the cache/service is unavailable.