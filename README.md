# \# StockFlow

# 

# StockFlow is an ASP.NET Core MVC web application designed to manage inventory operations for an establishment. It provides functionality for managing products and suppliers, recording deliveries, monitoring stock levels, and tracking inventory transactions.

# 

# The project was initially developed for the SoftUni ASP.NET Fundamentals course and subsequently extended with more advanced ASP.NET Core features and architectural improvements.

# 

# \## Features

# 

# \### Product Management

# \- Create, view, edit, and delete products.

# \- Manage product names, categories, prices, and stock quantities.

# \- Prevent deletion of products associated with existing deliveries or stock transactions.

# 

# \### Supplier Management

# \- Create, view, edit, and delete suppliers.

# \- Store supplier contact information.

# \- Prevent deletion of suppliers associated with existing deliveries.

# 

# \### Delivery Management

# \- Record incoming deliveries from suppliers.

# \- Associate deliveries with products and suppliers.

# \- Automatically update product stock quantities when deliveries are recorded.

# \- Maintain delivery history and details.

# 

# \### Inventory Tracking

# \- Automatically generate incoming stock transactions when deliveries are recorded.

# \- Track transaction types, quantities, dates, and descriptions.

# \- Search transactions by product name.

# \- Filter transactions by transaction type.

# \- Navigate transaction records using pagination.

# 

# \### User Authentication and Authorization

# \- ASP.NET Core Identity authentication.

# \- Two application roles: User and Administrator.

# \- Automatic assignment of the User role during registration.

# \- Administrator account seeding.

# \- Protected administrator dashboard using MVC Areas.

# 

# \## Technologies Used

# 

# \- C#

# \- ASP.NET Core MVC (.NET 8)

# \- Entity Framework Core

# \- Microsoft SQL Server / LocalDB

# \- ASP.NET Core Identity

# \- Razor Views

# \- Bootstrap

# \- HTML and CSS

# \- xUnit

# \- EF Core InMemory Provider

# 

# \## Architecture

# 

# StockFlow follows the Model-View-Controller (MVC) architectural pattern.

# 

# The application separates its responsibilities into several main components:

# 

# \- \*\*Models:\*\* Represent application entities, including Product, Supplier, Delivery, DeliveryItem, and StockTransaction.

# \- \*\*Views:\*\* Razor views responsible for displaying application data and providing user interfaces.

# \- \*\*Controllers:\*\* Handle incoming HTTP requests, validate submitted data, and coordinate application operations.

# \- \*\*Services:\*\* Contain application business logic and database operations, keeping controllers separated from implementation details.

# \- \*\*Data:\*\* Contains the Entity Framework Core database context and database initialization logic.

# \- \*\*Areas:\*\* Separate application sections, including the protected Admin area.

# 

# \### Service Layer

# 

# The application uses dependency injection to register and provide service implementations.

# 

# The following services are implemented:

# 

# \- \*\*ProductService:\*\* Handles product retrieval, creation, updates, and deletion.

# \- \*\*SupplierService:\*\* Handles supplier management and deletion restrictions.

# \- \*\*DeliveryService:\*\* Handles delivery creation, supplier association, stock updates, and transaction generation.

# \- \*\*StockTransactionService:\*\* Handles transaction retrieval, filtering, searching, and pagination.

# 

# Service interfaces are used to provide abstraction and reduce coupling between controllers and business logic.

# 

# \## Database

# 

# StockFlow uses Entity Framework Core with Microsoft SQL Server LocalDB.

# 

# The database contains the following main entities:

# 

# \- Product

# \- Supplier

# \- Delivery

# \- DeliveryItem

# \- StockTransaction

# \- ApplicationUser

# 

# Entity relationships are configured through the application's database context. Database migrations are used to manage schema changes.

# 

# \## Validation and Security

# 

# The application implements multiple validation and security measures:

# 

# \- Server-side validation using Data Annotations and ModelState.

# \- Client-side validation through Razor validation helpers.

# \- Required fields, string length restrictions, numeric ranges, and email validation.

# \- Anti-forgery token validation on form submissions.

# \- Authorization requirements for protected controllers and administrator functionality.

# \- Restricted model binding to reduce overposting risks.

# \- Explicit updates of editable entity properties.

# \- Protection against deleting products and suppliers referenced by existing records.

# \- Validation of delivery quantities and selected products.

# \- Prevention of stock quantity overflow.

# \- Razor's default HTML output encoding to help prevent XSS vulnerabilities.

# \- Entity Framework Core parameterized queries to help prevent SQL injection.

# 

# \## Error Handling

# 

# The application includes custom error pages for:

# 

# \- HTTP 404 – Not Found.

# \- HTTP 500 – Internal Server Error.

# 

# ASP.NET Core middleware is configured to handle exceptions and redirect unsupported status codes to the appropriate error page.

# 

# \## Database Seeding

# 

# StockFlow includes a database initialization class responsible for inserting initial suppliers and products when the corresponding database tables are empty.

# 

# The application also initializes the required Identity roles and creates the administrator account using credentials supplied through configuration and User Secrets.

# 

# Existing database records are preserved during normal initialization.

# 

# \## Unit Testing

# 

# The project includes a separate `StockFlow.Tests` xUnit test project.

# 

# The tests cover the application's service layer, including:

# 

# \- Product creation, retrieval, updates, and deletion.

# \- Delivery creation, supplier handling, stock updates, and invalid input handling.

# \- Supplier management and deletion restrictions.

# \- Stock transaction retrieval, filtering, and pagination.

# 

# The project uses the EF Core InMemory provider to test database-related service operations.

# 

# Coverage is measured using Coverlet to verify the assignment's requirement of at least 65% coverage of business logic implemented in services.

# 

# \## Requirements

# 

# To run StockFlow locally, you need:

# 

# \- .NET 8 SDK

# \- Visual Studio 2022 with ASP.NET and web development support

# \- Microsoft SQL Server LocalDB

# 

# \## Setup and Running

# 

# 1\. Clone or download the repository.

# 2\. Open the solution in Visual Studio.

# 3\. Check the database connection string in `appsettings.json`.

# 4\. Configure the administrator seed credentials using ASP.NET Core User Secrets:

# &#x20;  - `AdminSeed:Email`

# &#x20;  - `AdminSeed:Password`

# 5\. Open the Package Manager Console.

# 6\. Apply the Entity Framework Core migrations:

# 

# &#x20;  `Update-Database`

# 

# 7\. Build and run the application.

# 

# The database initializer will automatically populate the initial supplier and product records when the corresponding tables are empty.

# 

# \## Running Unit Tests

# 

# To execute the unit tests:

# 

# 1\. Open the solution in Visual Studio.

# 2\. Open Test Explorer.

# 3\. Select \*\*Run All Tests\*\*.

# 

# Alternatively, run the following command from the solution directory:

# 

# `dotnet test`

# 

# \## Project Purpose

# 

# StockFlow was developed as an educational project for the SoftUni ASP.NET Fundamentals and ASP.NET Advanced courses.

# 

# The project demonstrates practical implementation of ASP.NET Core MVC, Entity Framework Core, database relationships, authentication and authorization, dependency injection, service-layer architecture, validation, security practices, and unit testing.

