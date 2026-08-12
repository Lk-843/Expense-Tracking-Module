# Expense Tracking Module with Exception Handling

## Project Overview

The **Expense Tracking Module** is a .NET C# console application designed to manage daily expenses. It allows users to add, view, calculate, and delete expenses while using exception handling to manage invalid inputs and errors.

## Features

- Add new expenses
- View all expenses
- Calculate total expenses
- Delete an expense by ID
- Validate expense data
- Handle invalid user input
- Custom exception handling

## Technologies Used

- C#
- .NET
- Console Application
- `List<T>` for in-memory data storage

## Project Structure

```text
ExpenseTracking/
├── Program.cs
├── Expense
│   ├── Id
│   ├── Category
│   ├── Amount
│   └── Description
├── ExpenseManager
│   ├── AddExpense()
│   ├── ViewExpenses()
│   ├── CalculateTotal()
│   └── DeleteExpense()
└── InvalidExpenseException
```

## Application Menu

```text
===== EXPENSE TRACKER =====
1. Add Expense
2. View Expenses
3. Calculate Total
4. Delete Expense
5. Exit
```

## Exception Handling

The application handles:

- `InvalidExpenseException` – Invalid expense amount, empty category, or missing expense ID
- `FormatException` – Invalid numerical input
- `Exception` – Unexpected runtime errors

Example:

```text
Enter Amount: -500
Error: Expense amount must be greater than zero.
```

## How to Run

Make sure the .NET SDK is installed.

```bash
dotnet build
dotnet run
```

## Concepts Demonstrated

- Object-Oriented Programming
- Classes and Objects
- Properties and Constructors
- Encapsulation
- Collections
- Methods
- Custom Exceptions
- `try-catch`
- Input Validation
- Exception Handling

## Future Enhancements

- SQL Server database integration
- User authentication
- Edit/update expenses
- Expense search and filtering
- Monthly expense reports
- Charts and analytics
- ASP.NET Core web interface

## Conclusion

The Expense Tracking Module demonstrates how to build a simple expense management system in C# .NET while applying object-oriented programming and exception handling concepts.
