# Enterprise User Management System

## Overview

This project is a comprehensive, enterprise-grade user management system built with .NET 8 Aspire, Clean Architecture, and a React frontend. It provides a robust foundation for managing users, roles, permissions, and auditing within a modern, scalable architecture.

## Features

- **Authentication:** Secure JWT-based authentication with refresh tokens.
- **User Management:** Full CRUD operations for users, including soft-deletes and role assignments.
- **Role & Permission Management:** Granular control over application access through roles and permissions.
- **Role-Based Access Control (RBAC):** Middleware-enforced access control for API endpoints.
- **Audit Logging:** Automatic logging of all significant data changes (Creations, Updates, Deletes).
- **Clean Architecture:** A well-structured backend with distinct layers for Domain, Application, and Infrastructure.
- **React Frontend:** A modern, responsive admin dashboard built with React, TypeScript, and Material-UI.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (includes npm)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or Docker for a containerized instance)
- A code editor like [Visual Studio Code](https://code.visualstudio.com/) or [Visual Studio](https://visualstudio.microsoft.com/).

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd EnterpriseUserManagement
```

### 2. Configure Backend Secrets

The backend requires a connection string for the SQL Server database and settings for JWT.

1.  Navigate to the `EnterpriseUserManagement.ApiService` project:
    ```bash
    cd src/EnterpriseUserManagement.ApiService
    ```
2.  Initialize user secrets:
    ```bash
    dotnet user-secrets init
    ```
3.  Set the required secrets:
    ```bash
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Your_SQL_Server_Connection_String"
    dotnet user-secrets set "JwtSettings:Secret" "Your_Super_Secret_And_Long_Key_For_JWT"
    dotnet user-secrets set "JwtSettings:Issuer" "YourApp"
    dotnet user-secrets set "JwtSettings:Audience" "YourApp"
    ```
    - Replace `"Your_SQL_Server_Connection_String"` with your actual connection string.
    - Replace `"Your_Super_Secret_And_Long_Key_For_JWT"` with a long, random string.

### 3. Apply Database Migrations

Once the connection string is set, you need to create the database schema from the existing migrations.

1.  Navigate to the `EnterpriseUserManagement.ApiService` project directory.
2.  Run the following command to apply migrations:
    ```bash
    dotnet ef database update
    ```
    This will create the database and seed it with the initial data (admin user, default roles, etc.).

### 4. Install Frontend Dependencies

1.  Navigate to the React client app directory:
    ```bash
    cd ../EnterpriseUserManagement.Web/ClientApp
    ```
2.  Install the npm packages:
    ```bash
    npm install
    ```

### 5. Run the Application

1.  Navigate to the root directory of the solution.
2.  Run the .NET Aspire host project:
    ```bash
    dotnet run --project src/EnterpriseUserManagement.AppHost
    ```
    This will start both the backend API and the frontend React application. The Aspire dashboard will open in your browser, showing the status of both services.

-   The **API service** will be available at the URL shown in the Aspire dashboard (e.g., `http://localhost:5123`).
-   The **frontend** will be available at its respective URL (e.g., `https://localhost:44422`).

## Running Tests

To run the backend unit and integration tests:

1.  Navigate to the root directory.
2.  Run the `dotnet test` command:
    ```bash
    dotnet test
    ```
    This will discover and run all tests in the solution.

## Project Structure

The solution follows the principles of **Clean Architecture**:

-   `src/EnterpriseUserManagement.Domain`: Contains the core business entities and domain logic.
-   `src/EnterpriseUserManagement.Application`: Contains application logic, services, DTOs, and interfaces. It orchestrates the domain layer.
-   `src/EnterpriseUserManagement.Infrastructure`: Contains implementations for external concerns like the database (EF Core), authentication, and other services.
-   `src/EnterpriseUserManagement.ApiService`: The ASP.NET Core Web API project that exposes the application logic via RESTful endpoints.
-   `src/EnterpriseUserManagement.Web`: The frontend project containing the React + TypeScript single-page application.
-   `src/EnterpriseUserManagement.AppHost`: The .NET Aspire application host that orchestrates the running of all services.
-   `tests/`: Contains all unit and integration tests.
