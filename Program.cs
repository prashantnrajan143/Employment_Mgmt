
using System;
using System.Globalization;
using Microsoft.Data.Sqlite;

// SQLite Database Connection // est again
//ok ok k
string connectionString = "Data Source=employees.db";

// Create Database and Employees Table
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    string createTableSql = @"
        CREATE TABLE IF NOT EXISTS Employees
        (
            Id TEXT PRIMARY KEY,
            Name TEXT NOT NULL,
            Salary TEXT NOT NULL
        );";

    using var command = new SqliteCommand(
        createTableSql, connection);

    command.ExecuteNonQuery();
}

Console.WriteLine("Database Connected Successfully!");

// Main Menu
while (true)
{
    Console.WriteLine("\n===== EMPLOYEE MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Add Employee");
    Console.WriteLine("2. View Employees");
    Console.WriteLine("3. Search Employee");
    Console.WriteLine("4. Delete Employee");
    Console.WriteLine("5. Exit");
    Console.Write("Enter your choice: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            AddEmployee();
            break;

        case "2":
            ViewEmployees();
            break;

        case "3":
            SearchEmployee();
            break;

        case "4":
            DeleteEmployee();
            break;

        case "5":
            Console.WriteLine("Thank you!");
            return;

        default:
            Console.WriteLine("Invalid choice. Try again.");
            break;
    }
}

// ADD EMPLOYEE
void AddEmployee()
{
    Console.Write("Enter Employee ID: ");
    string id = (Console.ReadLine() ?? "").Trim();

    Console.Write("Enter Employee Name: ");
    string name = (Console.ReadLine() ?? "").Trim();

    Console.Write("Enter Employee Salary: ");
    string salaryInput = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(id) ||
        string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("ID and Name cannot be empty.");
        return;
    }

    if (!decimal.TryParse(
        salaryInput,
        out decimal salary) || salary < 0)
    {
        Console.WriteLine("Invalid salary.");
        return;
    }

    using var connection =
        new SqliteConnection(connectionString);

    connection.Open();

    string sql = @"
        INSERT INTO Employees (Id, Name, Salary)
        VALUES (@id, @name, @salary);";

    using var command =
        new SqliteCommand(sql, connection);

    command.Parameters.AddWithValue("@id", id);
    command.Parameters.AddWithValue("@name", name);
    command.Parameters.AddWithValue(
        "@salary",
        salary.ToString(CultureInfo.InvariantCulture));

    try
    {
        command.ExecuteNonQuery();
        Console.WriteLine("Employee Added Successfully!");
    }
    catch (SqliteException ex)
        when (ex.SqliteErrorCode == 19)
    {
        Console.WriteLine(
            "Employee ID already exists.");
    }
}

// VIEW EMPLOYEES
void ViewEmployees()
{
    using var connection =
        new SqliteConnection(connectionString);

    connection.Open();

    string sql = "SELECT Id, Name, Salary FROM Employees;";

    using var command =
        new SqliteCommand(sql, connection);

    using var reader = command.ExecuteReader();

    Console.WriteLine("\n===== EMPLOYEE LIST =====");

    bool found = false;

    while (reader.Read())
    {
        found = true;

        Console.WriteLine("------------------------");
        Console.WriteLine("ID: " + reader.GetString(0));
        Console.WriteLine("Name: " + reader.GetString(1));
        Console.WriteLine("Salary: " + reader.GetString(2));
    }

    if (!found)
    {
        Console.WriteLine("No employees found.");
    }
}

// SEARCH EMPLOYEE
void SearchEmployee()
{
    Console.Write("Enter Employee ID to Search: ");
    string id = (Console.ReadLine() ?? "").Trim();

    using var connection =
        new SqliteConnection(connectionString);

    connection.Open();

    string sql = @"
        SELECT Id, Name, Salary
        FROM Employees
        WHERE Id = @id;";

    using var command =
        new SqliteCommand(sql, connection);

    command.Parameters.AddWithValue("@id", id);

    using var reader = command.ExecuteReader();

    if (reader.Read())
    {
        Console.WriteLine("\nEmployee Found!");
        Console.WriteLine("ID: " + reader.GetString(0));
        Console.WriteLine("Name: " + reader.GetString(1));
        Console.WriteLine("Salary: " + reader.GetString(2));
    }
    else
    {
        Console.WriteLine("Employee Not Found.");
    }
}

// DELETE EMPLOYEE
void DeleteEmployee()
{
    Console.Write("Enter Employee ID to Delete: ");
    string id = (Console.ReadLine() ?? "").Trim();

    using var connection =
        new SqliteConnection(connectionString);

    connection.Open();

    string sql = "DELETE FROM Employees WHERE Id = @id;";

    using var command =
        new SqliteCommand(sql, connection);

    command.Parameters.AddWithValue("@id", id);

    int rowsAffected = command.ExecuteNonQuery();

    if (rowsAffected > 0)
    {
        Console.WriteLine("Employee Deleted Successfully!");
    }
    else
    {
        Console.WriteLine("Employee Not Found.");
    }
}
