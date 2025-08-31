# Blue Schedule API - Backend .NET 9

A contact management system developed in .NET 9 with complete CRUD functionality for managing contacts (name, email, phone).

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture and Patterns](#architecture-and-patterns)
- [Tech Stack](#tech-stack)
- [Database Schema](#database-schema)
- [API Routes](#api-routes)
- [Requirements](#requirements)
- [Local Development](#local-development)

## Overview

Blue Schedule API is a modern contact management system built with .NET 9, following clean architecture principles and best practices. The system provides comprehensive user authentication and contact management functionality with robust validation and error handling.

## Features

- **Authentication and Authorization**: Complete login system, registration, refresh token, and revocation
- **Contact CRUD**: Create, read, update, and delete contacts
- **Search and Filters**: Search by name, email, and phone with pagination and sorting
- **Favorites**: Contact favoriting system
- **Soft Delete**: Contact activation/deactivation

## Architecture and Patterns

### Clean Architecture
The project follows Clean Architecture principles with clear separation of concerns:

- **Domain Layer**: Core business entities and interfaces
- **Application Layer**: Business logic, use cases, and DTOs
- **Infrastructure Layer**: Data access, external services, and implementations
- **Presentation Layer**: API controllers and middleware

### Design Patterns Implemented
- **Repository Pattern**: Data layer abstraction
- **Service Layer**: Centralized business logic
- **Dependency Injection**: Control inversion
- **Unit of Work**: Transaction management
- **CQRS**: Command and query separation (optional enhancement)

## Tech Stack

- **.NET 9**: Core framework
- **Entity Framework Core**: ORM for data access
- **Dapper**: Optimized queries when needed
- **AutoMapper**: Object-to-object mapping
- **FluentValidation**: Fluent and expressive validations
- **Swagger/OpenAPI**: API documentation
- **RabbitMQ**: Messaging (optional)
- **Docker**: Containerization (optional)

## Database Schema

The system uses a MySQL database with a simple but effective relational design:

![Database Schema](assets/database.png)

### 1. Users Table
User management and authentication.

| Column | Type | Description |
|--------|------|------------|
| Id | int (PK, Identity) | Primary key |
| Uuid | uniqueidentifier | For public reference |
| Name | varchar(200) | User name |
| Email | varchar(200) (Unique) | Login and identification |
| Photo | LONGTEXT | Base64 encoded image data (up to 5GB) |
| PasswordHash | varchar(500) | Password stored with hash (BCrypt) |
| CreatedAt | datetime | Creation date |
| UpdatedAt | datetime | Last update |
| IsActive | tinyint(1) | User active/inactive |

### 2. Contacts Table
Contact storage with user relationship.

| Column | Type | Description |
|--------|------|------------|
| Id | int (PK, Identity) | Primary key |
| Uuid | uniqueidentifier | For public reference |
| UserId | int (FK → Users.Id) | Contact owner |
| Photo | LONGTEXT | Base64 encoded image data (up to 5GB) |
| Name | varchar(200) | Contact name |
| Email | varchar(200) | Contact email |
| Phone | varchar(20) | Phone number |
| Favorite | tinyint(1) | Favorite contact (true/false) |
| Status | varchar(20) | "Active" / "Inactive" (soft delete) |
| CreatedAt | datetime | Creation date |
| UpdatedAt | datetime | Last update |

## API Routes

### Authentication
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Register new user
- `POST /api/auth/refresh` - Refresh access token
- `POST /api/auth/revoke` - Revoke token

### Users
- `GET /api/users/profile` - Get current user profile
- `GET /api/users/{uuid}` - Get user by UUID
- `PUT /api/users/profile` - Update current user profile
- `PUT /api/users/change-password` - Change current user password
- `DELETE /api/users/profile` - Deactivate current user account

### Contacts
- `POST /api/contacts` - Create new contact
- `GET /api/contacts` - List contacts (with search, sorting, and pagination)
- `GET /api/contacts/{uuid}` - Get specific contact details
- `GET /api/contacts/favorites` - List favorite contacts
- `PUT /api/contacts/{uuid}` - Update contact
- `DELETE /api/contacts/{uuid}` - Remove contact (soft delete)
- `PATCH /api/contacts/{uuid}/favorite` - Mark/unmark as favorite
- `PATCH /api/contacts/{uuid}/status` - Activate/deactivate contact

## Requirements

### Mandatory
- [x] Complete CRUD for contacts
- [x] Business rules and validations
- [x] Design patterns (Repository, Services, Controllers, Interfaces)
- [x] Dependency injection
- [x] Entity Framework
- [x] Helper libraries (Dapper, AutoMapper, FluentValidation)
- [x] Swagger documentation
- [x] Organized and clean code
- [x] Test coverage

### Additional
- [x] Authentication and security
- [x] Dockerfile
- [x] Configurable database

## Local Development

### Prerequisites
- .NET 9 SDK
- MySQL Server (running on localhost:3306)
- Visual Studio 2022+ or Visual Studio Code

### Setup
1. Clone the repository
2. Update the connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=agenda_db;Uid=root;Pwd=root;CharSet=utf8mb4;"
}
```
3. Run database migrations:
```bash
# From the solution root
cd Agenda.API
dotnet ef database update -p ../Agenda.Infrastructure

# Or to create a new migration
dotnet ef migrations add MigrationName -p ../Agenda.Infrastructure

# To reset database (drop and recreate)
dotnet ef database drop --force
dotnet ef database update
```
4. Start the application:
```bash
cd Agenda.API
dotnet run
```

## Implementation Analysis

### Structure and Architecture
The project was implemented following Clean Architecture principles with a clear separation of concerns:

1. **Agenda.Domain**: Contains business entities (User, Contact), repository and service interfaces.
2. **Agenda.Application**: Implements business logic through services (UserService, ContactService, AuthService).
3. **Agenda.Infrastructure**: Manages data access with Entity Framework Core, including repositories and migrations.
4. **Agenda.API**: Exposes RESTful endpoints through controllers with JWT authentication.
5. **Agenda.Tests**: Contains unit and integration tests to validate functionality.

### Implemented Flows

#### Authentication and Authorization
- **Login**: Complete authentication with JWT token generation
- **Registration**: Creation of new users with unique email validation
- **Refresh Token**: Token renewal without requiring re-authentication
- **Token Revocation**: Invalidation of active tokens

#### User Management
- **User Profile**: Retrieving and updating authenticated user data
- **UUID Query**: Access to specific user data (with permission validation)

#### Contact Management
- **Complete CRUD**: Creation, reading, updating, and deletion (soft delete) of contacts
- **Advanced Search**: Filter by name, email, and phone with pagination
- **Sorting**: Multiple sorting criteria (name, email, phone, date)
- **Favorites**: Marking and listing favorite contacts
- **Activation/Deactivation**: Implementation of soft delete for contacts

### Implemented Security
- **JWT Authentication**: Secure tokens with configurable expiration time
- **Route Protection**: Authorization middleware on protected endpoints
- **Password Hashing**: Use of BCrypt for secure storage
- **Ownership Validation**: Verification that the user owns the accessed resource

### Technologies Used
- **Entity Framework Core**: ORM for data access with MySQL
- **AutoMapper**: Object-to-object mapping for DTOs
- **FluentValidation**: Input data validation
- **Swagger/OpenAPI**: Interactive API documentation
- **JWT Authentication**: Token-based authentication

### Strengths
1. **Clean Architecture**: Clear separation of responsibilities
2. **Robust Security**: JWT authentication and password hashing
3. **Complete Validation**: Input validation on all endpoints
4. **Documentation**: Detailed Swagger with usage examples
5. **Error Handling**: Consistent exception handling

### Testing

The project includes comprehensive unit and integration tests to ensure code quality and reliability.

#### Running Tests
```bash
# Navigate to solution root
cd C:\Users\Dione\Documents\Blue\blue-schedule-api

# Run all tests with detailed output
dotnet test

# Run tests from specific project only
dotnet test Agenda.Tests

# Run tests with minimal console output
dotnet test --logger "console;verbosity=minimal"

# Run tests with coverage report (requires coverlet)
dotnet test --collect:"XPlat Code Coverage"

# Run tests and generate detailed test results
dotnet test --logger "trx;LogFileName=TestResults.trx"

# Run specific test by filter (example)
dotnet test --filter "TestCategory=Unit"
```

#### Test Structure
The test project (`Agenda.Tests`) contains:
- **Unit Tests**: Test individual components in isolation
- **Integration Tests**: Test API endpoints and database interactions
- **Repository Tests**: Validate data access layer functionality
- **Service Tests**: Verify business logic implementation

#### Test Categories
- **ContactService Tests**: CRUD operations, business rules validation
- **AuthService Tests**: Authentication, JWT token generation
- **Repository Tests**: Database operations, entity relationships
- **Controller Tests**: API endpoint behavior, response validation

#### Prerequisites for Testing
- MySQL test database (automatically created during tests)
- .NET 9 SDK installed
- All project dependencies restored (`dotnet restore`)

### Default Credentials
The system is seeded with an admin user:
- Email: admin@blueagenda.com.br
- Password: admin123

### API Documentation
Once running, access the Swagger documentation at:
```
http://localhost:5123/swagger
```

### Project Structure
The project structure follows Clean Architecture principles:

```
blue-schedule-api/
├── Agenda.Domain/           # Core entities, interfaces, business rules
│   ├── Entities/            # Domain models
│   └── Interfaces/          # Repository and service contracts
│
├── Agenda.Application/      # Application use cases
│   ├── DTOs/                # Data transfer objects
│   ├── Mappings/            # AutoMapper profiles
│   ├── Services/            # Business logic implementation
│   └── Validators/          # Input validation
│
├── Agenda.Infrastructure/   # External concerns
│   ├── Data/                # Database context
│   ├── Repositories/        # Data access implementation
│   └── Migrations/          # Database migrations
│
├── Agenda.API/              # Presentation layer
│   ├── Controllers/         # API endpoints
│   └── Middleware/          # Request/response processing
│
└── Agenda.Tests/            # Unit and integration tests
```