# 🏦 Banking Management System

A desktop-based Banking Management System built with **C#, Windows Forms, SQL Server, and .NET Framework 4.8**.

The project demonstrates object-oriented programming, three-layer architecture, database management, secure user operations, banking transactions, and unit testing using xUnit and Moq.

---

## ✨ Features

### 👥 Client Management
- Add new clients.
- Display all clients.
- Search for clients.
- Update client information.
- Find and delete clients.

### 👤 User Management
- User authentication.
- Add and manage users.
- Update user information.
- Role-based permissions.
- User access control.

### 💳 Banking Transactions
- Deposit money.
- Withdraw money.
- Transfer funds between accounts.
- View transaction history.
- Retrieve transactions by account.
- Track account balances.

### 📊 Dashboard
- Total users.
- Total clients.
- Total transactions.
- Total account balance.
- Recent transactions.
- Transaction summaries.

### 🔐 Security
- OTP verification.
- Password reset functionality.
- Reset token validation.
- Permission-based access control.
- Current user session management.

---

## 🛠️ Technologies

| Technology | Purpose |
|:---|:---|
| C# | Main programming language |
| .NET Framework 4.8 | Application framework |
| Windows Forms | Desktop user interface |
| SQL Server | Relational database |
| ADO.NET | Database connectivity |
| xUnit | Unit testing framework |
| Moq | Mocking dependencies |
| Visual Studio | Development environment |

---

## 🏗️ Architecture

The application follows a **Three-Layer Architecture**, separating the user interface, business logic, and database operations.

```text
Banking Management System
│
├── BANK_WITH_C_
│   └── Presentation Layer
│       ├── Windows Forms
│       └── User Interface
│
├── BankingBusiness
│   └── Business Logic Layer
│       ├── Business Classes
│       ├── Validation
│       ├── Permission Management
│       └── Data Interfaces
│
├── Banking_DataAccess
│   └── Data Access Layer
│       ├── SQL Operations
│       └── Database Queries
│
└── Banking.Tests
    └── Unit Testing
        ├── CustomerTests
        ├── UserTests
        ├── TransactionTests
        ├── PermissionTests
        ├── CurrentUserTests
        └── DashboardTests
```

### Layer Responsibilities

| Layer | Responsibility |
|:---|:---|
| Presentation Layer | Handles user interaction and displays information |
| Business Logic Layer | Handles business rules, validation, and permissions |
| Data Access Layer | Communicates with SQL Server |
| Testing Layer | Tests business logic independently |

### Design Principles

- Separation of Concerns.
- Object-Oriented Programming (OOP).
- Dependency Injection.
- Interface-Based Design.
- Adapter Pattern.
- Maintainable and testable code.

---

## 🧪 Unit Testing

The project includes a dedicated testing project: **Banking.Tests**.

It uses:

- **xUnit** — Writing and executing unit tests.
- **Moq** — Creating mock dependencies and isolating business logic.

### Tested Components

| Test Category | Description |
|:---|:---|
| CurrentUserTests | User session management |
| CustomerTests | Customer business operations |
| UserTests | User management operations |
| PermissionTests | Permission validation |
| RequirePermissionTests | Access control enforcement |
| TransactionTests | Banking transaction operations |
| TransactionTypeTests | Deposit, withdrawal, and transfer logic |
| DashboardTests | Dashboard data operations |

### Testing Approach

The Business Layer uses interfaces and constructor injection to make Data Access dependencies replaceable with mock objects.

This allows business logic to be tested without connecting to a real SQL Server database.

Example:

```csharp
var mockData = new Mock<ICustomerData>();

var customerService = new clsCustomer(mockData.Object);
```

Tests follow the **Arrange – Act – Assert (AAA)** pattern.

```csharp
// Arrange
var mockData = new Mock<ICustomerData>();

// Act
var customerService = new clsCustomer(mockData.Object);

// Assert
Assert.NotNull(customerService);
```

### Running Tests

1. Open the solution in Visual Studio.
2. Open **Test → Test Explorer**.
3. Build the solution.
4. Click **Run All Tests**.

---

## 🗄️ Database

The application uses **Microsoft SQL Server** for persistent data storage.

Database operations are handled by the Data Access Layer using ADO.NET.

The database supports the application's main operations, including:

- Client records.
- User accounts.
- Account balances.
- Banking transactions.
- Transaction types.
- OTP and password reset operations.

---

## ⚙️ Requirements

Before running the application, make sure you have:

- Windows operating system.
- Visual Studio.
- .NET Framework 4.8 Developer Pack.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).

---

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/Anouar-Derja/PrBank-Management-System.git
```

### 2. Open the Solution

Open the `.sln` file in Visual Studio.

### 3. Configure the Database

Configure the SQL Server connection string according to your local database environment.

Make sure the database and required tables are available.

### 4. Build the Solution

In Visual Studio:

- Select **Build → Build Solution**.
- Resolve any configuration errors if necessary.

### 5. Run the Application

Set `BANK_WITH_C_` as the startup project and press **F5**.

---

## 📸 Screenshots

Add screenshots of your actual application to showcase its interface.

### Dashboard

![Dashboard Screenshot](Screenshots/dashboard.png)

### Client Management

![Client Management Screenshot](Screenshots/clients.png)

### Banking Transactions

![Transactions Screenshot](Screenshots/transactions.png)

### Login

![Login Screenshot](Screenshots/login.png)

---

## 🎯 Project Objectives

- Apply object-oriented programming principles.
- Implement a maintainable three-layer architecture.
- Separate business logic from database operations.
- Apply dependency injection and interface-based design.
- Improve code maintainability and testability.
- Practice unit testing with xUnit and Moq.
- Build a structured desktop banking application.

---

## 👨‍💻 Author

**Anouar Derja**

Backend-Focused Software Developer

- **GitHub:** [Anouar-Derja](https://github.com/Anouar-Derja)
- **Location:** Morocco 🇲🇦

---

⭐ If you find this project interesting, consider giving it a star!
