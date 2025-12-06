# Employee Management System with SQL Database

A **web-based admin portal** built with **ASP.NET Web Forms** and **C#**, designed for managing departments and employees in an organization. This system provides CRUD (Create, Read, Update, Delete) functionality for both departments and employees, with validations and restrictions to ensure data integrity. The application uses **SQL Server** as the database and **Bootstrap 5** for a responsive user interface.  

---

## Features

### Department Management
- **List of Departments**  
  Displays all departments in a table with details like Department ID, Name, and Description.

- **Add New Department**  
  - Form validation ensures the **Department Name is required**.  
  - Adds a new department to the database.

- **Edit Department Details**  
  - Edit any department’s name or description.  
  - Changes are immediately reflected in the department list and dropdown used for employee assignment.

- **Delete Department**  
  - Departments **cannot be deleted** if employees are assigned to them.  
  - Displays an appropriate warning message if deletion is not allowed.

---

### Employee Management
- **List of Employees**  
  Shows all employee details including Name, Email, Phone, Salary, Join Date, and Department.

- **Add New Employee**  
  - Form includes fields for Name, Email, Phone, Salary, Join Date, and Department.  
  - **Department dropdown** is dynamically populated from the Department table.  
  - Validates **email format** and ensures **unique email addresses**.  
  - Join date cannot be in the future.

- **Edit Employee Details**  
  - Edit all employee details including department assignment.  
  - Updates are reflected immediately in the employee list.

- **Delete Employee**  
  - Removes an employee from the database after confirmation.

- **Employee Details View (Read Only)**  
  - Displays employee information in the employee list without editing mode.

---

## Technologies Used
- **ASP.NET Web Forms (C#)**
- **SQL Server** for database storage
- **Bootstrap 5** for responsive design
- **ADO.NET** for database connectivity

---

## Database Structure

### Department Table
| Column Name           | Data Type      | Description                  |
|-----------------------|---------------|------------------------------|
| DepartmentId          | INT (PK)      | Unique ID for department     |
| DepartmentName        | NVARCHAR(100) | Name of the department       |
| DepartmentDescription | NVARCHAR(255) | Description of the department |

### Employee Table
| Column Name | Data Type        | Description                   |
|-------------|----------------|-------------------------------|
| EmployeeId  | INT (PK)        | Unique ID for employee        |
| FullName    | NVARCHAR(100)   | Employee name                 |
| Email       | NVARCHAR(100)   | Employee email (unique)       |
| Phone       | NVARCHAR(20)    | Employee phone number         |
| Salary      | DECIMAL(18,2)   | Employee salary               |
| JoinDate    | DATE            | Joining date of the employee  |
| DepartmentId| INT (FK)        | Reference to Department table |

## Screenshot

<img width="1920" height="1581" alt="screencapture-localhost-44335-DepartmentAndEmployeePage-aspx-2025-12-06-15_35_45" src="https://github.com/user-attachments/assets/7a3363d8-ef86-42e7-bb48-307d795f0ad0" />

---

## Setup and Usage

1. **Open the project** in **Visual Studio**.

2. **Update the connection string** in `Web.config` to connect to your SQL Server database:

  `<connectionStrings>
	<add name="EmployeeManagementDBConnection"
		 connectionString="Data Source=YOUR_SERVER; Initial Catalog=YOUR_DB_NAME; Integrated Security=True" providerName="System.Data.SqlClient" />
</connectionStrings>`

3. **Build and run the project in Visual Studio.**

## Notes
- Ensure **SQL Server** is running and the database is properly set up.
- Departments **cannot be deleted** if any employees are assigned.
- Employee emails must be **unique** and properly formatted.
- Join dates **cannot be in the future**.

> This project is built as part of learning the ASP.NET framework.  
> Feedback is always welcome and appreciated!'

### Happy Coding! 🚀

