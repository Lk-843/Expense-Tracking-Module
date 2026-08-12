using System;
using System.Collections.Generic;

namespace ExpenseTracking
{
    // Custom Exception
    public class InvalidExpenseException : Exception
    {
        public InvalidExpenseException(string message)
            : base(message)
        {
        }
    }

    // Expense Model
    public class Expense
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }

        public Expense(int id, string category, double amount, string description)
        {
            Id = id;
            Category = category;
            Amount = amount;
            Description = description;
        }

        public void Display()
        {
            Console.WriteLine(
                $"ID: {Id} | Category: {Category} | Amount: ₹{Amount} | Description: {Description}"
            );
        }
    }

    // Expense Manager
    public class ExpenseManager
    {
        private readonly List<Expense> expenses = new List<Expense>();

        public void AddExpense(Expense expense)
        {
            if (expense.Amount <= 0)
            {
                throw new InvalidExpenseException(
                    "Expense amount must be greater than zero."
                );
            }

            if (string.IsNullOrWhiteSpace(expense.Category))
            {
                throw new InvalidExpenseException(
                    "Category cannot be empty."
                );
            }

            expenses.Add(expense);
            Console.WriteLine("Expense added successfully!");
        }

        public void ViewExpenses()
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            Console.WriteLine("\n--- Expense List ---");

            foreach (Expense expense in expenses)
            {
                expense.Display();
            }
        }

        public void CalculateTotal()
        {
            double total = 0;

            foreach (Expense expense in expenses)
            {
                total += expense.Amount;
            }

            Console.WriteLine($"\nTotal Expense: ₹{total}");
        }

        public void DeleteExpense(int id)
        {
            Expense expense = expenses.Find(e => e.Id == id);

            if (expense == null)
            {
                throw new InvalidExpenseException(
                    "Expense with given ID was not found."
                );
            }

            expenses.Remove(expense);
            Console.WriteLine("Expense deleted successfully!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ExpenseManager manager = new ExpenseManager();

            while (true)
            {
                Console.WriteLine("\n===== EXPENSE TRACKER =====");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View Expenses");
                Console.WriteLine("3. Calculate Total");
                Console.WriteLine("4. Delete Expense");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                try
                {
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter Expense ID: ");
                            int id = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter Category: ");
                            string category = Console.ReadLine() ?? "";

                            Console.Write("Enter Amount: ");
                            double amount = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter Description: ");
                            string description = Console.ReadLine() ?? "";

                            Expense expense = new Expense(
                                id,
                                category,
                                amount,
                                description
                            );

                            manager.AddExpense(expense);
                            break;

                        case 2:
                            manager.ViewExpenses();
                            break;

                        case 3:
                            manager.CalculateTotal();
                            break;

                        case 4:
                            Console.Write("Enter Expense ID to delete: ");
                            int deleteId = Convert.ToInt32(Console.ReadLine());

                            manager.DeleteExpense(deleteId);
                            break;

                        case 5:
                            Console.WriteLine("Thank you!");
                            return;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (InvalidExpenseException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter valid input.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected Error: " + ex.Message);
                }
            }
        }
    }
}
