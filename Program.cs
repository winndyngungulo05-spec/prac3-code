using System;
using System.Collections.Generic;

class Expense
{
    public string Category { get; set; }
    public double Amount { get; set; }
    public string Description { get; set; }

    public Expense(string category, double amount, string description)
    {
        Category = category;
        Amount = amount;
        Description = description;
    }

    public void DisplayExpense()
    {
        Console.WriteLine($"Category: {Category}");
        Console.WriteLine($"Amount: ₹{Amount}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine("-------------------------");
    }
}

class ExpenseTracker
{
    private List<Expense> expenses = new List<Expense>();

    public void AddExpense()
    {
        try
        {
            Console.Write("Enter category: ");
            string category = Console.ReadLine();

            Console.Write("Enter amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (amount <= 0)
            {
                throw new Exception("Amount must be greater than zero.");
            }

            Console.Write("Enter description: ");
            string description = Console.ReadLine();

            expenses.Add(new Expense(category, amount, description));

            Console.WriteLine("Expense added successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid number for the amount.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    public void ViewExpenses()
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses recorded.");
            return;
        }

        Console.WriteLine("\n===== Expense List =====");

        foreach (Expense expense in expenses)
        {
            expense.DisplayExpense();
        }
    }

    public void ShowTotal()
    {
        double total = 0;

        foreach (Expense expense in expenses)
        {
            total += expense.Amount;
        }

        Console.WriteLine($"Total Expenses: ₹{total}");
    }
}

class Program
{
    static void Main()
    {
        ExpenseTracker tracker = new ExpenseTracker();

        while (true)
        {
            Console.WriteLine("\n===== EXPENSE TRACKING SYSTEM =====");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View Expenses");
            Console.WriteLine("3. Show Total");
            Console.WriteLine("4. Exit");

            try
            {
                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        tracker.AddExpense();
                        break;

                    case 2:
                        tracker.ViewExpenses();
                        break;

                    case 3:
                        tracker.ShowTotal();
                        break;

                    case 4:
                        Console.WriteLine("Exiting program...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please select 1-4.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid menu number.");
            }
        }
    }
}