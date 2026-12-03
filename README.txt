# 🏦 Banking Management System

A desktop-based Banking Management System developed using **C#, Windows Forms, SQL Server, and .NET Framework 4.8**.

The project focuses on clean architecture, object-oriented programming, database management, secure user authentication, transaction processing, and unit testing.

## ✨ Features

### 👥 Client Management
- Add new clients
- Display and search clients
- Update client information
- Find and delete clients

### 👤 User Management
- User authentication and login
- Add, update, and manage users
- Role-based permissions
- User access control

### 💳 Banking Transactions
- Deposit money
- Withdraw money
- Transfer funds between accounts
- View transaction history
- Track account balances

### 📊 Dashboard
- Total users
- Total clients
- Total transactions
- Total account balance
- Recent transactions
- Transaction summaries

### 🔐 Security
- JWT-based authentication where applicable
- OTP verification
- Password reset functionality
- Permission-based access control

## 🛠️ Technologies

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET Framework 4.8 | Application framework |
| Windows Forms | Desktop user interface |
| SQL Server | Database management |
| ADO.NET | Database connectivity |
| Entity Framework Core | Not used / update if applicable |
| xUnit | Unit testing |
| Moq | Mocking dependencies |
| Visual Studio | Development environment |

## 🏗️ Architecture

The application follows a **Three-Layer Architecture** to separate responsibilities and improve maintainability.

```text
Banking Management System
│
├── BANK_WITH_C_           Presentation Layer
│   ├── Windows Forms
│   └── User Interface
│
├── BankingBusiness        Business Logic Layer
│   ├── Business Classes
│   ├── Validation
│   ├── Permissions
│   └── Data Interfaces
│
├── Banking_DataAccess     Data Access Layer
│   ├── SQL Operations
│   └── Database Queries
│
└── Banking.Tests          Unit Testing
    ├── CustomerTests
    ├── UserTests
    ├── TransactionTests
    ├── PermissionTests
    ├── CurrentUserTests
    └── DashboardTests
```

### Layer Responsibilities

- **Presentation Layer:** Handles user interaction and displays application data.
- **Business Logic Layer:** Handles business rules, validation, permissions, and application logic.
- **Data Access Layer:** Handles communication with SQL Server.
- **Testing Layer:** Tests business logic independently using xUnit and Moq.

## 🧪 Unit Testing

The project includes a dedicated unit testing project using **xUnit and Moq**.

Testing focuses on:

- Customer management
- User management
- Banking transactions
- Transaction types
- Dashboard operations
- User permissions
- Current user session management

### Testing Approach

The Business Layer uses interfaces and dependency injection to make data access dependencies mockable.

This allows unit tests to verify business logic without requiring a real SQL Server database.

Example:

```csharp
var mockData = new Mock<ICustomerData>();

var customerService = new clsCustomer(mockData.Object);
```

Run the tests using Visual Studio Test Explorer or:

```bash
dotnet test
```

## ⚙️ Requirements

- Windows
- Visual Studio
- .NET Framework 4.8 Developer Pack
- SQL Server
- SQL Server Management Studio (SSMS)

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone YOUR_REPOSITORY_URL
```

### 2. Open the solution

Open the `.sln` file using Visual Studio.

### 3. Configure the database

Update the database connection string in the application's configuration file.

```xml
<connectionStrings>
    <add name="YourConnectionName"
         connectionString="YOUR_SQL_SERVER_CONNECTION_STRING"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 4. Set the startup project

Set `BANK_WITH_C_` as the startup project.

### 5. Build and run

Build the solution and run the application.

## 📸 Screenshots

Add screenshots of your application here.

| Dashboard | Client Management |
|---|---|
| Add dashboard screenshot | Add client management screenshot |

| Transactions | Login |
|---|---|
| Add transaction screenshot | Add login screenshot |

## 📁 Project Structure

```text
Banking-Management-System/
│
├── BANK_WITH_C_/
├── BankingBusiness/
├── Banking_DataAccess/
├── Banking.Tests/
├── BankingManagementSystem.sln
└── README.md
```

## 🎯 Project Objectives

- Apply object-oriented programming principles.
- Implement a maintainable three-layer architecture.
- Separate business logic from database operations.
- Use interfaces and dependency injection.
- Implement unit testing with xUnit and Moq.
- Improve code quality, maintainability, and testability.

## 👨‍💻 Author

**Anouar Derja**

Backend-Focused Software Developer

- GitHub: [Anouar-Derja](https://github.com/Anouar-Derja)
- Location: Morocco 🇲🇦

---

⭐ If you find this project useful, consider giving it a star!
