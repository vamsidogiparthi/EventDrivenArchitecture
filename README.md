## Introduction:
This repository contains a starter template for building a microservice with Event Driven Architecture using .NET 9, C#, Minimal APIs. The project is structured to promote separation of concerns, scalability, and maintainability.

## Features:
- Event Driven Architecture: The system is divided into multiple sub microservices which communicate asynchronously.
- .NET 9 and C#: Leverages the latest features of .NET 9 and C# for building high-performance applications.
- Minimal APIs: Utilizes Minimal APIs for a lightweight and efficient way to create HTTP APIs.
- Dependency Injection: Built-in support for dependency injection to manage service lifetimes and dependencies.
- MartenDB Integration: Example integration with MartenDB for document database capabilities.
- PostgreSQL Support: Example integration with PostgreSQL for relational database needs.
- MediatR: Implements MediatR for handling commands and queries in a clean and decoupled manner.
- Carter: Uses Carter for building modular and testable HTTP APIs.
- RabbitMQ: Integrates RabbitMQ for message brokering and asynchronous communication between services.
- MassTransit: Utilizes MassTransit for simplifying message-based applications.
- FluentValidation: Integrates FluentValidation for robust input validation.
- Docker Support: Dockerfile included for containerizing the application.
- Docker Compose: Docker Compose file included for orchestrating multi-container applications.

## Project Structure:
- Services: This folder contains two sub-microservices, PizzaOrdering.API and PizzaPreparationService.Subscriber.
- Common: This folder contains shared utilities, models, and configurations used across the services.

## Prerequisites:
- .NET 9 SDK.
- Docker (for containerization).
- Docker Desktop.

## Installation:
- Clone the repository: `git clone https://github.com/vamsidogiparthi/EventDrivenArchitecture`
- Running the Application with Docker Compose:
- Set Docker Compose Project as Startup Project.
- Start without Debugging (Ctrl + F5).
- The API application will be accessible at https://localhost:6080.


## Conclusion:
To learn more about Event Driven Architecture, Minimal APIs, and the technologies used in this project. Please refer to https://medium.com/@vamsidogiparthi/learn-microservice-internal-architectures-part-1-vertical-slice-6083cc4b36a4.