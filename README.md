# Product Management API

## Overview

A RESTful Product Management API built with ASP.NET Core 8 following Clean Architecture principles.

## Features

- CRUD Operations
- JWT Authentication
- Entity Framework Core
- SQL Server
- Pagination
- FluentValidation
- Global Exception Handling
- Swagger Documentation
- Docker Support
- Unit Testing (xUnit + Moq)

## Technologies

- ASP.NET Core 8
- C#
- Entity Framework Core
- SQL Server
- JWT
- Swagger
- FluentValidation
- Docker
- xUnit
- Moq

## Project Structure

ProductManagement.API
ProductManagement.Application
ProductManagement.Infrastructure
ProductManagement.Domain
ProductManagement.Tests

## Setup

1. Clone the repository
git clone <repository-url>


2. Restore packages
dotnet restore


3. Update the connection string in `appsettings.json`

4. Apply migrations
Update-Database


5. Run the project
dotnet run


## API Documentation

Open:

```
http://localhost:5000/swagger
```

## Author

Niyati Borkute