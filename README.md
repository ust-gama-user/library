# Library Management System

A console-based library management system built with C# and .NET, demonstrating Clean Architecture principles and the Repository pattern.

## Project Structure

The solution is organized into three main layers following Clean Architecture:

```
AccelerateDevGHCopilot/
├── src/
│   ├── Library.ApplicationCore/          # Domain & Business Logic Layer
│   │   ├── Entities/                     # Domain models
│   │   │   ├── Author.cs
│   │   │   ├── Book.cs
│   │   │   ├── BookItem.cs
│   │   │   ├── Loan.cs
│   │   │   └── Patron.cs
│   │   ├── Enums/                        # Status enumerations
│   │   │   ├── EnumHelper.cs
│   │   │   ├── LoanExtensionStatus.cs
│   │   │   ├── LoanReturnStatus.cs
│   │   │   └── MembershipRenewalStatus.cs
│   │   ├── Interfaces/                   # Service & Repository contracts
│   │   │   ├── ILoanRepository.cs
│   │   │   ├── ILoanService.cs
│   │   │   ├── IPatronRepository.cs
│   │   │   └── IPatronService.cs
│   │   └── Services/                     # Business logic implementations
│   │       ├── LoanService.cs
│   │       └── PatronService.cs
│   │
│   ├── Library.Infrastructure/           # Data Access Layer
│   │   └── Data/
│   │       ├── JsonData.cs               # In-memory data store & JSON I/O
│   │       ├── JsonLoanRepository.cs     # Loan repository implementation
│   │       └── JsonPatronRepository.cs   # Patron repository implementation
│   │
│   └── Library.Console/                  # Presentation Layer
│       ├── Program.cs                    # Application entry point
│       ├── ConsoleApp.cs                 # Main application controller
│       ├── ConsoleState.cs               # UI state enumeration
│       ├── CommonActions.cs              # User action constants
│       ├── appSettings.json              # Configuration file
│       └── Json/                         # Data files
│           ├── Authors.json
│           ├── Books.json
│           ├── BookItems.json
│           ├── Loans.json
│           └── Patrons.json
│
└── tests/
    └── UnitTests/                        # Test Suite
        ├── LoanFactory.cs                # Test data factory for loans
        ├── PatronFactory.cs              # Test data factory for patrons
        └── ApplicationCore/
            ├── LoanService/
            │   ├── ExtendLoan.cs
            │   └── ReturnLoan.cs
            └── PatronService/
                └── RenewMembership.cs
```

## Key Classes and Interfaces

### Domain Entities

- **`Patron`** - Represents library members who can borrow books
- **`Author`** - Represents book authors
- **`Book`** - Represents book titles in the catalog
- **`BookItem`** - Represents physical copies of books (a book may have multiple copies)
- **`Loan`** - Represents the borrowing relationship between a patron and a book item

### Service Interfaces

#### `ILoanService`
Defines business operations for loan management:
- `ReturnLoan(int loanId)` - Process book returns
- `ExtendLoan(int loanId)` - Extend loan due dates

#### `IPatronService`
Defines business operations for patron management:
- `RenewMembership(int patronId)` - Renew patron memberships

### Repository Interfaces

#### `ILoanRepository`
Defines data access operations for loans:
- `GetLoan(int loanId)` - Retrieve a specific loan
- `UpdateLoan(Loan loan)` - Update loan details

#### `IPatronRepository`
Defines data access operations for patrons:
- `SearchPatrons(string searchInput)` - Search for patrons by name
- `GetPatron(int id)` - Retrieve a specific patron
- `UpdatePatron(Patron patron)` - Update patron details

### Core Classes

#### `JsonData`
Centralized in-memory data store that manages JSON file I/O operations:
- Loads all data from JSON files on first use (lazy loading)
- Provides methods to save changes back to JSON files
- Handles object population (joins) to create fully hydrated entity graphs

#### `ConsoleApp`
Main application controller implementing a state machine pattern:
- Manages application flow through different states (PatronSearch, PatronSearchResults, PatronDetails, LoanDetails)
- Orchestrates interactions between user input and business services
- Handles UI rendering and navigation

#### `LoanService` & `PatronService`
Implement business logic for loan and patron operations:
- Enforce business rules (e.g., membership validation, loan limits)
- Coordinate with repositories for data persistence
- Return status codes indicating operation outcomes

## Architecture Principles

The solution demonstrates several key design patterns and principles:

- **Clean Architecture** - Clear separation between domain, application, and infrastructure layers
- **Dependency Inversion** - High-level modules depend on abstractions (interfaces), not concrete implementations
- **Repository Pattern** - Abstracts data access logic from business logic
- **Dependency Injection** - Uses Microsoft.Extensions.DependencyInjection for loose coupling
- **State Machine Pattern** - Manages UI flow through distinct states
- **Factory Pattern** - Test factories for creating test data

## Usage

### Prerequisites

- .NET 10.0 SDK or later

### Running the Application

1. Navigate to the console project directory:
   ```bash
   cd src/Library.Console
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

### Application Features

The console application provides the following functionality:

1. **Search for Patrons**
   - Enter a name or partial name to search
   - View matching results

2. **View Patron Details**
   - Select a patron from search results
   - View membership information
   - View all active loans

3. **Manage Loans**
   - Extend loan due dates
   - Return borrowed books
   - View loan status and history

4. **Renew Memberships**
   - Renew expired or expiring patron memberships

### Running Tests

Navigate to the test project and run:
```bash
cd tests/UnitTests
dotnet test
```

### Configuration

The application uses `appSettings.json` to configure JSON file paths. Default structure:
```json
{
  "JsonPaths": {
    "Authors": "Json/Authors.json",
    "Books": "Json/Books.json",
    "BookItems": "Json/BookItems.json",
    "Loans": "Json/Loans.json",
    "Patrons": "Json/Patrons.json"
  }
}
```

## Data Storage

The application uses JSON files for data persistence:
- **Authors.json** - Author records
- **Books.json** - Book catalog
- **BookItems.json** - Physical inventory
- **Loans.json** - Active and historical loans
- **Patrons.json** - Library member records (currently contains 50 patrons)

All data is loaded into memory on application startup and saved back to JSON files when modified.

## Limitations

- **No concurrency control** - Not suitable for multi-user scenarios
- **In-memory storage** - All data must fit in memory
- **No transaction support** - Partial failures may leave data inconsistent
- **Limited query capabilities** - Uses linear search algorithms
- **No loan creation** - Currently only supports managing existing loans (extend/return)

## License

This project is provided for educational purposes.
