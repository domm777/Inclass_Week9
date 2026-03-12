# MN In-Class Week 9 – API Gateway with Microservices

## Overview

This project demonstrates a **basic microservice architecture** using **ASP.NET Core** and **YARP (Yet Another Reverse Proxy)**.

The solution contains **three projects**:

* **MN_APIGateway** – API Gateway using YARP
* **MN_ServiceA** – Users Service
* **MN_ServiceB** – Products Service

The **API Gateway acts as the entry point** for all client requests and forwards traffic to the appropriate backend service.

---

# Architecture

Client requests flow through the **API Gateway**, which routes them to the correct microservice.

```
Client
   │
   ▼
API Gateway (YARP)
   │
   ├── /users-service/*  →  MN_ServiceA
   │
   └── /products-service/*  →  MN_ServiceB
```

Each service runs independently on its own port.

---

# Technologies Used

* ASP.NET Core Web API
* YARP (Yet Another Reverse Proxy)
* C#
* .NET 6 / .NET 7
* Visual Studio

---

# Project Structure

```
MN_InclassWeek9
│
├── MN_APIGateway
│   ├── Controllers
│   ├── Program.cs
│   └── appsettings.json
│
├── MN_ServiceA
│   ├── Controllers
│   │   └── WeatherForecastController.cs
│   ├── Program.cs
│   └── appsettings.json
│
└── MN_ServiceB
    ├── Controllers
    │   └── WeatherForecastController.cs
    ├── Program.cs
    └── appsettings.json
```

---

# API Gateway Configuration

The API Gateway is configured using **YARP** in `appsettings.json`.

Two routes are defined:

| Route                 | Service   | Destination             |
| --------------------- | --------- | ----------------------- |
| `/users-service/*`    | Service A | `http://localhost:5213` |
| `/products-service/*` | Service B | `http://localhost:5288` |

Example configuration:

```json
"ReverseProxy": {
  "Routes": {
    "users-route": {
      "ClusterId": "users-cluster",
      "Match": {
        "Path": "/users-service/{**catch-all}"
      },
      "Transforms": [
        { "PathPattern": "{**catch-all}" }
      ]
    },
    "products-route": {
      "ClusterId": "products-cluster",
      "Match": {
        "Path": "/products-service/{**catch-all}"
      },
      "Transforms": [
        { "PathPattern": "{**catch-all}" }
      ]
    }
  }
}
```

The **Transforms section removes the prefix** (`users-service` or `products-service`) before forwarding the request to the backend service.

---

# Running the Project

1. Open the solution in **Visual Studio**
2. Set **Multiple Startup Projects**
3. Start the following projects:

* MN_APIGateway
* MN_ServiceA
* MN_ServiceB

Then run the solution.

---

# Example Requests

### Direct Service Call

Service A

```
http://localhost:5213/WeatherForecast
```

Service B

```
http://localhost:5288/WeatherForecast
```

---

### Through API Gateway

Users Service

```
http://localhost:<gateway-port>/users-service/WeatherForecast
```

Products Service

```
http://localhost:<gateway-port>/products-service/WeatherForecast
```

The API Gateway forwards the request to the appropriate backend service.

---

# Rate Limiting

Originally, the configuration included a **RateLimiterPolicy** for the products route.

Due to configuration issues during testing, the **rate limiter was removed** so the gateway could successfully forward requests to the services.

---

# Key Concepts Demonstrated

* Microservice architecture
* API Gateway pattern
* Reverse proxy routing
* Request path transformations
* Service separation

---

# Author

Student: *[Your Name]*
Course: *Enterprise Development / Web Services*
Assignment: **In-Class Week 9 – API Gateway with YARP**
