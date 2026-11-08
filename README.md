
# ConsultantWebPage 🏡

### Full-Stack Real Estate Platform | ASP.NET Core · React · TypeScript · SQL Server

ConsultantWebPage is a full-stack web application designed for the real estate industry, combining a public property showcase with an administrative dashboard for managing real estate content, users, and client interactions.

The project is being developed as a personal software engineering initiative, with a strong focus on clean code, software architecture, maintainability, and continuous technical improvement.

> **Project Status:** Active Development — Architecture Refactoring and Frontend Modernization

## 📸 Project Preview

![Administrative Dashboard](docs/images/admin-dashboard.png)

*Administrative dashboard — work in progress.*

## 🎯 Project Goals

The main objectives are to:

- Build a modern and responsive real estate website.
- Provide property listings and detailed property information.
- Support user authentication and role-based authorization.
- Develop an administrative dashboard for managing platform content.
- Support client engagement through leads, property evaluations, and other interactions.
- Apply software engineering practices to improve scalability, maintainability, and code quality.

## 🛠️ Technology Stack

| Area | Technologies |
|---|---|
| Backend | C#, ASP.NET Core Web API, .NET 9 |
| Frontend | React, TypeScript, Vite |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Architecture | Clean Architecture, CQRS |
| Authentication | JWT Bearer Authentication |
| Password Security | BCrypt |
| API Documentation | Swagger / OpenAPI |
| Version Control | Git, GitHub |

## 🏗️ Software Architecture

The backend is being refactored towards **Clean Architecture**, introducing a clearer separation of responsibilities between the different application layers.

```text
ConsultantWebPage/
│
├── ConsultantWebPage.Domain/
│   └── Domain entities and business rules
│
├── ConsultantWebPage.Application/
│   ├── Application use cases
│   ├── Commands and Queries
│   ├── Interfaces
│   └── DTOs
│
├── ConsultantWebPage.Infrastructure/
│   ├── Entity Framework Core
│   ├── SQL Server persistence
│   ├── Repository implementations
│   └── Infrastructure services
│
├── ConsultantWebPage.API/
│   ├── Controllers
│   ├── Authentication
│   ├── Middleware
│   └── Application configuration
│
└── frontend/
    └── React and TypeScript application
```

### Clean Architecture

The solution separates business logic, application operations, infrastructure concerns, and HTTP endpoints.

This structure aims to improve testability, maintainability, and long-term extensibility.

### CQRS — Command Query Responsibility Segregation

The backend is introducing CQRS to distinguish operations that change application state from operations that retrieve data.

Examples include:

- Commands for creating or modifying application data.
- Queries for retrieving users, properties, and other resources.
- Application handlers responsible for executing specific use cases.

This refactoring is an ongoing process as the application evolves.

## ✨ Main Features

### Public Website

- Real estate property listings and detail pages.
- Property images and media integration.
- Real estate consultant information.
- Market-related articles and content.
- User registration and authentication.

### Personal User Area

- Favorite properties.
- Account settings.
- Property evaluation interface.
- Market information and DISC-related functionality under development.

### Administrative Dashboard

The administrative area includes interfaces for:

- Property management.
- Posts and content management.
- Consultant profile information.
- Testimonials.
- DISC-related content.
- Leads and client interactions.

**Note:** Some administrative routes, API integrations, and dashboard indicators are still being completed and validated.

## 🔐 Authentication and Authorization

The application uses JWT Bearer Authentication for secure API access.

The authentication flow includes:

1. User submits login credentials.
2. Backend retrieves the corresponding user from SQL Server.
3. Password is validated using BCrypt.
4. A JWT is generated after successful authentication.
5. The frontend stores the authentication state and handles navigation according to the user's role.

Administrative endpoints use authorization rules to restrict access to privileged operations.

## 🗄️ Database and Testing Environment

SQL Server is used as the relational database, with Entity Framework Core handling database access and persistence.

During development, a separate database was introduced to isolate testing activities from the original database.

This environment supports:

- Authentication testing.
- User and role validation.
- Database integration checks.
- Development and debugging without directly modifying the original data.

Further automated and integration testing remains part of the development roadmap.

## 🔄 Recent Technical Improvements

### Backend Refactoring

Reorganizing the backend into Domain, Application, Infrastructure, and API projects, with CQRS-based application operations.

### Migration to TypeScript

Migrating the frontend from JavaScript and JSX to TypeScript and TSX.

This migration has involved:

- Defining TypeScript interfaces.
- Improving type safety.
- Aligning API response types with frontend models.
- Reviewing component properties and shared types.
- Resolving compiler errors introduced during migration.

### Database Integration

Reviewing the communication between Entity Framework Core and SQL Server, including database configuration, authentication queries, and test database isolation.

### Administrative Dashboard

Developing and refining the administration interface while aligning frontend requests with the backend API.

## 🚀 Running the Project Locally

### Prerequisites

- .NET 9 SDK
- Node.js and npm
- Microsoft SQL Server
- Git

### 1. Clone the repository

```bash
git clone <repository-url>
cd ConsultantWebPage
```

### 2. Configure the Backend

Navigate to the API project:

```bash
cd ConsultantWebPage.API
```

Configure the SQL Server connection using .NET User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-sql-server-connection-string>"
```

Configure JWT settings securely:

```bash
dotnet user-secrets set "JwtSettings:Issuer" "ConsultantWebPage"
dotnet user-secrets set "JwtSettings:Audience" "ConsultantWebPage"
dotnet user-secrets set "JwtSettings:ExpirationMinutes" "60"
dotnet user-secrets set "JwtSettings:SecurityKey" "<your-secure-random-key>"
```

Never commit real database credentials or JWT signing keys.

### 3. Start the Backend

```bash
dotnet restore
dotnet run
```

Run these commands from the API directory.

The API is configured to run locally using the launch settings.

Swagger is available in the Development environment at:

```text
http://localhost:5170/swagger
```

Database schema and initial data must be configured before using database-dependent endpoints.

### 4. Start the Frontend

Open another terminal:

```bash
cd frontend
npm install
```

Create or configure a `.env` file:

```env
VITE_API_BASE_URL=http://localhost:5170/api
```

Start Vite:

```bash
npm run dev
```

Open the local URL displayed by Vite.

## 🗺️ Development Roadmap

- [x] Establish the initial React and ASP.NET Core application.
- [x] Integrate SQL Server using Entity Framework Core.
- [x] Implement JWT authentication.
- [x] Introduce a separate development test database.
- [x] Create the administrative dashboard structure.
- [ ] Complete the Clean Architecture and CQRS refactoring.
- [ ] Finalize the JavaScript-to-TypeScript migration and validation.
- [ ] Complete administrative routes and API integrations.
- [ ] Improve error handling and dashboard data loading.
- [ ] Expand automated and integration testing.
- [ ] Improve responsive design and user experience.
- [ ] Refine the visual identity for the real estate consultant.
- [ ] Prepare the application for deployment.

## 📚 What I'm Learning

This project has been an opportunity to develop practical knowledge in:

- Full-stack application development.
- Object-oriented programming with C#.
- ASP.NET Core Web API development.
- Clean Architecture and CQRS.
- React and TypeScript.
- REST API integration.
- Entity Framework Core and SQL Server.
- Authentication and authorization.
- Debugging, refactoring, and code maintainability.

One of the biggest lessons has been understanding that software development goes beyond implementing features: it also involves reviewing architectural decisions, improving existing code, and building software that can evolve over time.

## 👨‍💻 About the Developer

I am an aspiring Full-Stack Software Developer, currently transitioning into the software development industry.

My main focus is on C#, .NET, React, TypeScript, and SQL Server.

Through personal projects and continuous learning, I am strengthening my technical foundations and working towards my first professional opportunity as a Software Developer.

## 📄 Project Status

This is an ongoing personal development and learning project.

Some features are experimental, incomplete, or subject to further refactoring. The project is not currently presented as production-ready.
