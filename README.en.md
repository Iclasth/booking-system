# BookingSystem API - Appointment Management System

> 🇧🇷 *Procurando pela versão em Português? [Clique aqui](./README.md).*

![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft%20sql%20server&logoColor=white)

## 📌 About the Project

The **BookingSystem API** is a robust back-end system designed to digitalize and optimize schedule management for local businesses. The core goal is to provide a scalable infrastructure that enables barbershops, clinics, and other service providers to transition from paper-based scheduling to a modernized digital workflow.

This project serves as a high-level architectural template and a practical portfolio piece, demonstrating the application of fundamental and solid concepts within the .NET ecosystem.

## 🏗️ Architecture and Technologies

The project is structured following **Clean Architecture** principles, ensuring separation of concerns, maintainability, and readiness for future automated testing.

- **Framework:** .NET 8 / C#
- **Database:** SQL Server
- **ORM:** Entity Framework Core
- **Security & Authentication:** ASP.NET Core Identity & JWT (JSON Web Tokens)
- **Documentation:** Swagger / OpenAPI

## 🚀 Features

- [x] Database infrastructure setup and identity management.
- [ ] Registration and management of Providers and Services.
- [ ] Appointment engine with schedule conflict validation.
- [ ] Role-based authentication and authorization (Client, Provider, Admin).

## 📄 API Documentation

The API is fully documented via Swagger, allowing interactive visualization and testing of all endpoints.

<!-- *(Add a screenshot of your Swagger UI running here)*
`![Swagger UI](./docs/swagger-screenshot.png)` -->

## 🛠️ How to Run Locally

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Running SQL Server instance (LocalDB or full)

### Steps
1. Clone the repository:
   ```bash
   git clone [https://github.com/YourUser/BookingSystemAPI.git](https://github.com/YourUser/BookingSystemAPI.git)

2. Navigate to the project folder:

    ```Bash
    cd BookingSystemAPI/BookingSystem.API

3. Verify the connection string in the appsettings.json file:

    ```bash
    JSON
    "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BookingSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
    }

4. Apply the migrations to scaffold the database:

    ```Bash
    dotnet ef database update

5. Run the application:

    ```Bash
    dotnet run

## 🗺️ Roadmap and Next Steps
- Global exception handling implementation.

- Automated testing coverage (xUnit + Moq).

- Development of a simple User Interface (UI) using Angular.

- Future integration with messaging services (e.g., WhatsApp Bot for appointment notifications).

## 👨‍💻 Author
Iclei Arthur\
Junior Back-End Developer specialized in C# / .NET.

- LinkedIn

- 99Freelas