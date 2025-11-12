# Enterprise User Management System (Standard Web API)

## Overview

This project is a comprehensive, enterprise-grade user management system built with a **.NET 8 Web API**, Clean Architecture, and a **React** frontend. It provides a robust foundation for managing users, roles, permissions, and auditing within a modern, scalable architecture.

This version has been refactored from .NET Aspire to a standard, decoupled frontend/backend setup.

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
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or any other compatible EF Core provider)
- A code editor like [Visual Studio Code](https://code.visualstudio.com/) or [Visual Studio](https://visualstudio.microsoft.com/).

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd EnterpriseUserManagement
```

### 2. Configure the Backend (`ApiService`)

The backend requires a connection string for the database and JWT settings. These are configured in `appsettings.Development.json`.

1.  Navigate to the `ApiService` project:
    ```bash
    cd src/EnterpriseUserManagement.ApiService
    ```
2.  Open `appsettings.Development.json`.
3.  **Update the Connection String**:
    - Modify the `DefaultConnection` to point to your SQL Server instance.
4.  **Update JWT Secret**:
    - Change the `Secret` under `JwtSettings` to a long, random, and secure string.

### 3. Apply Database Migrations

Once the connection string is set, you need to create the database schema.

1.  From the `src/EnterpriseUserManagement.ApiService` project directory, run the following command:
    ```bash
    dotnet ef database update
    ```
    This will create the database and seed it with the initial data (admin user, default roles, etc.).

### 4. Run the Backend

1.  From the `src/EnterpriseUserManagement.ApiService` directory, start the backend server:
    ```bash
    dotnet run
    ```
    The API will now be running at `https://localhost:7123` and `http://localhost:5123`. You can access the Swagger UI at `https://localhost:7123/swagger`.

### 5. Configure and Run the Frontend (`Web`)

The frontend is configured to proxy API requests to the backend server.

1.  Open a **new terminal**.
2.  Navigate to the React client app directory:
    ```bash
    cd src/EnterpriseUserManagement.Web/ClientApp
    ```
3.  Install the npm packages:
    ```bash
    npm install
    ```
4.  Start the frontend development server:
    ```bash
    npm start
    ```
    The React application will open in your browser, typically at `https://localhost:44422`. Any API calls it makes will be proxied to the backend at `https://localhost:7123`.

## Running Tests

To run the backend unit tests:

1.  Navigate to the solution's root directory.
2.  Run the `dotnet test` command:
    ```bash
    dotnet test
    ```

## Project Structure

The solution follows the principles of **Clean Architecture**:

-   `src/EnterpriseUserManagement.Domain`: Contains the core business entities.
-   `src/EnterpriseUserManagement.Application`: Contains application logic, services, DTOs, and interfaces.
-   `src/EnterpriseUserManagement.Infrastructure`: Implements external concerns like the database (EF Core).
-   `src/EnterpriseUserManagement.ApiService`: The ASP.NET Core Web API project.
-   `src/EnterpriseUserManagement.Web`: The frontend project (React + TypeScript).
-   `tests/`: Contains all unit and integration tests.
