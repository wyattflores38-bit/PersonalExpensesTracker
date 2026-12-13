using System;

namespace InteractiveExpenseTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var repository = new ExpenseRepository();
            var manager = new ExpenseManager(repository);

            Console.WriteLine("=========================================");
            Console.WriteLine("      INTERACTIVE EXPENSE TRACKER        ");
            Console.WriteLine("=========================================");

            if (!manager.HasBudget)
            {
                while (true)
                {
                    Console.Write("Enter your total budget (PHP): ");
                    if (double.TryParse(Console.ReadLine(), out double budgetInput) &&
                        manager.TrySetBudget(budgetInput, out string budgetError))
                    {
                        break;
                    }
                    Console.WriteLine("Invalid amount. Please enter a positive number.\n");
                }
            }

            while (true)
            {
                Console.Clear();
                double totalSpent = manager.CalculateTotalSpent();
                double remaining = manager.CalculateRemaining();

                Console.WriteLine("=========================================");
                Console.WriteLine($" Budget: PHP {manager.Budget:N2} | Remaining: PHP {remaining:N2}");
                Console.WriteLine("=========================================");
                Console.WriteLine("1 - Add New Expense");
                Console.WriteLine("2 - View All Expenses");
                Console.WriteLine("3 - View Summary by Category");
                Console.WriteLine("x - Exit");
                Console.Write("\nChoose an option: ");

                string? choice = Console.ReadLine()?.Trim().ToLower();

                if (choice == "x")
                {
                    Console.WriteLine("\nGoodbye! Keep saving!");
                    break;
                }

                switch (choice)
                {
                    case "1":
                        AddExpense(manager);
                        break;
                    case "2":
                        ViewAllExpenses(manager, totalSpent);
                        break;
                    case "3":
                        ViewCategorySummary(manager);
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice. Press Enter to try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void AddExpense(ExpenseManager manager)
        {
            Console.WriteLine("\n--- ADD NEW EXPENSE ---");
            Console.Write("What did you buy? (e.g., Lunch, Electric Bill): ");
            string? desc = Console.ReadLine();

            Console.WriteLine("\nSelect Category:");
            Console.WriteLine("1 - Food & Drinks");
            Console.WriteLine("2 - Bills & Utilities");
            Console.WriteLine("3 - Transportation");
            Console.WriteLine("4 - Entertainment / Others");
            Console.Write("Category number: ");

            string category = ExpenseManager.MapCategoryChoice(Console.ReadLine());

            double amount = 0;
            while (true)
            {
                Console.Write("Enter cost (PHP): ");
                if (double.TryParse(Console.ReadLine(), out amount) && amount > 0)
                {
                    break;
                }
                Console.WriteLine("Please enter a valid positive number.");
            }

            if (!manager.TryAddExpense(desc, category, amount, out string error))
            {
                Console.WriteLine($"\n{error}");
            }
            else
            {
                Console.WriteLine("\nExpense added! Press Enter to return to menu...");
            }

            Console.ReadLine();
        }

        static void ViewAllExpenses(ExpenseManager manager, double totalSpent)
        {
            Console.WriteLine("\n--- EXPENSE HISTORY ---");
            var expenses = manager.Expenses;

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses recorded yet.");
            }
            else
            {
                for (int i = 0; i < expenses.Count; i++)
                {
                    var item = expenses[i];
                    Console.WriteLine($"{i + 1}. [{item.Category}] {item.Description} - PHP {item.Amount:N2}");
                }
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine($"Total Spent: PHP {totalSpent:N2}");
            }

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }

        static void ViewCategorySummary(ExpenseManager manager)
        {
            Console.WriteLine("\n--- SPENDING BY CATEGORY ---");
            var summary = manager.GetCategorySummary();

            foreach (string cat in ExpenseManager.Categories)
            {
                double catTotal = summary.TryGetValue(cat, out double val) ? val : 0;
                Console.WriteLine($"{cat}: PHP {catTotal:N2}");
            }

            Console.WriteLine("\nPress Enter to return to menu...");
            Console.ReadLine();
        }
    }
}