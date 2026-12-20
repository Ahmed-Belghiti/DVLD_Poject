
# DVLD – Driving & Vehicle License Department Management System

A desktop application for managing driving license services, including people, drivers, users, applications, driving tests, license issuance, payments, and transaction history.

The project is developed using **C#**, **Windows Forms**, **ADO.NET**, and **Microsoft SQL Server**, following a **Three-Tier Architecture** to promote separation of concerns, maintainability, and code reusability.

---

## Overview

The DVLD Management System is designed to organize and manage the main operations of a driving license department through a centralized desktop application.

It provides functionality for managing people and drivers, processing license applications, scheduling and managing driving tests, issuing licenses, handling payments, and tracking operational history.

The system focuses on structured database management, reusable components, and a modular application architecture.

---

## Main Features

### 1. People Management

- Add, update, view, and manage people records.
- Maintain personal information in a centralized database.
- Support the management of people associated with different system operations.

### 2. Drivers Management

- Manage driver records.
- Associate drivers with their personal information.
- Track driving-related information and license records.

### 3. User Management

- Manage system users.
- Maintain user information and records.
- Organize access to the application's management functionalities.

### 4. Applications Management

- Create and manage driving license applications.
- Manage different license application types.
- Configure application types and their associated fees.
- Track application statuses and related operations.

### 5. Driving Tests Management

Manage the different stages of driving license tests:

- **Vision Test:** Manage vision test appointments and results.
- **Written Test:** Manage theoretical examination appointments and results.
- **Street Test:** Manage practical driving test appointments and results.

The system maintains test information and history to support the tracking of the application process.

### 6. License Management

- Issue driving licenses based on the required application and test process.
- Manage active and inactive licenses.
- Maintain license-related information.
- Track license status and associated records.

### 7. Payments and Fees

- Manage fees associated with application types and services.
- Record payment transactions.
- Track payment information and payment history.
- Associate payments with their corresponding operations.

### 8. History and Tracking

Maintain historical records of important system operations, including:

- Application transactions.
- Payment transactions.
- Driving test records and results.
- License issuance and status changes.
- Other relevant management operations.

This provides a clearer view of previous operations and helps maintain data traceability.

---

## Technologies & Tools

| Technology | Usage |
|---|---|
| C# | Main programming language |
| Windows Forms | Desktop user interface |
| ADO.NET | Database connectivity and data access |
| Microsoft SQL Server | Relational database management |
| Visual Studio | Development environment |
| SQL | Database queries and operations |

---

## Database Setup & Configuration

To run the DVLD Management System, you must first create and configure the SQL Server database on your local machine.

The complete database creation script is included in the repository:

```text
DataBase/
└── DataBaseScript.sql
```

### Prerequisites

Make sure you have installed the following tools:

- **Microsoft SQL Server:** Database engine.
- **SQL Server Management Studio (SSMS):** For managing the database and executing SQL scripts.
- **Visual Studio:** For opening and running the application.

### 1. Clone the Repository

Clone the project to your local machine:

```bash
git clone https://github.com/Ahmed-Belghiti/DVLD.git
```

Alternatively, download the repository as a ZIP file and extract it.

### 2. Create the Database

The `DataBaseScript.sql` file contains the database creation script, including the database structure and initial data.

Follow these steps:

1. Open SQL Server Management Studio (SSMS).
2. Connect to your local SQL Server instance.
3. Open the `DataBase/DataBaseScript.sql` file from the cloned repository.
4. Execute the script by pressing **F5** or clicking **Execute**.
5. Verify that the database and its tables have been created successfully.

### 3. Configure the Database Connection

After creating the database, make sure the connection string used by the application matches your local SQL Server instance.

For example, if you are using the default SQL Server instance:

```xml
<connectionStrings>
    <add name="DVLD"
         connectionString="Server=.;Database=DVLD;Integrated Security=True;"
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```

If you are using SQL Server Express, your server name might be:

```text
.\SQLEXPRESS
```

Update the connection string accordingly if your SQL Server instance uses a different name.

### 4. Run the Application

Once the database has been created and the connection string has been configured:

1. Open `DVLD.sln` using Visual Studio.
2. Restore any required NuGet packages, if applicable.
3. Build the solution.
4. Run the application.

The DVLD Management System should now be connected to your local SQL Server database.

### Important Notes

- The database script must be executed before running the application.
- Each developer uses their own local SQL Server database.
- The database connection string may need to be adjusted depending on the local SQL Server instance name.
- No database files from the author's machine are required.
- Make sure the SQL Server service is running before launching the application.

---

## Software Architecture

The application follows a **Three-Tier Architecture**, separating the presentation, business logic, and data access responsibilities.

This separation makes the application easier to maintain, extend, test, and reuse.

### Architecture Overview

```text
                  DVLD Application
                         |
             Presentation Layer
              (Windows Forms UI)
                         |
                  Business Layer
                (Business Logic)
                         |
                 Data Access Layer
                     (ADO.NET)
                         |
                 SQL Server Database
```

### 1. Presentation Layer

Responsible for the graphical user interface and user interactions.

- Windows Forms for application screens.
- User Controls for reusable interface components.
- Events and delegates for communication and event handling.
- Interaction with the Business Layer.

### 2. Business Layer

Responsible for the application's business rules and operations.

- Processing application workflows.
- Managing people, drivers, users, and licenses.
- Handling validation and business rules.
- Managing test and payment operations.
- Coordinating communication between the Presentation and Data Access Layers.

### 3. Data Access Layer

Responsible for communication with Microsoft SQL Server through ADO.NET.

- Executing SQL queries and commands.
- Retrieving and modifying database records.
- Managing database connections.
- Separating database operations from business logic.

---

## Object-Oriented Programming & Design Concepts

The project applies several OOP principles and programming techniques to improve reusability, maintainability, and organization.

- **Classes and Objects:** Organizing application entities and operations into structured classes.
- **Class Libraries:** Separating functionality into reusable projects and components.
- **Encapsulation:** Organizing data and operations behind well-defined interfaces.
- **Inheritance:** Reusing and extending common functionality between related classes.
- **Composition:** Building complex functionality by combining cooperating objects.
- **Events and Delegates:** Supporting event-driven programming and communication between components.
- **User Controls:** Creating reusable graphical interface components.
- **Separation of Concerns:** Keeping presentation, business rules, and database operations independent.
- **Divide and Conquer:** Breaking complex system operations into smaller, manageable components.

These concepts help reduce code duplication and make future modifications easier.

---

## Database Design

The project uses **Microsoft SQL Server** as its relational database management system.

The database is designed to organize information and maintain relationships between the different entities involved in driving license management.

### Database Concepts Applied

- **Relational Database Modeling:** Structuring data into related tables.
- **Relationships:** Defining relationships between people, drivers, users, applications, tests, licenses, and payments.
- **Normalization:** Organizing data to reduce unnecessary duplication and improve consistency.
- **Denormalization:** Applying it where appropriate to support specific data retrieval or performance requirements.
- **Generalization and Specialization:** Modeling common attributes and distinguishing between related entity types where appropriate.
- **Constraints:** Using database constraints to enforce data integrity and validity.
- **Referential Integrity:** Maintaining consistency between related records.

The database design supports the application's business operations while keeping data organized and consistent.

---

## Project Structure

The solution is organized into separate projects according to their responsibilities.

```text
DVLD/
│
├── Presentation/
│   ├── Windows Forms
│   ├── User Controls
│   └── UI Event Handling
│
├── Business/
│   ├── Business Classes
│   └── Business Rules
│
├── DataAccess/
│   ├── Data Access Classes
│   └── ADO.NET Operations
│
├── DataBase/
│   └── DataBaseScript.sql
│
├── .gitignore
├── README.md
└── DVLD.sln
```

---

## Author

**Developed as a software development project using C#, Windows Forms, ADO.NET, and Microsoft SQL Server.**

GitHub: [Ahmed Belghiti](https://github.com/Ahmed-Belghiti)

---

## License

This project is publicly available for educational and portfolio purposes. All rights are reserved by the author. No permission is granted to use, modify, or distribute the source code without prior authorization.
