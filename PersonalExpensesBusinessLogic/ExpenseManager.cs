using System;
using System.Collections.Generic;
using System.Linq;

namespace InteractiveExpenseTracker
{
    public class ExpenseManager
    {
        public static readonly string[] Categories =
        {
            "Food & Drinks",
            "Bills & Utilities",
            "Transportation",
            "Entertainment",
            "Gadgets",
            "Others"
        };

        private readonly ExpenseRepository _repository;
        private readonly ExpenseStoreModel _store;

        public ExpenseManager() : this(new ExpenseRepository())
        {
        }

        public ExpenseManager(ExpenseRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _store = _repository.Load();
        }

        public bool HasBudget => _store.Budget > 0;

        public double Budget => _store.Budget;

        public IReadOnlyList<ExpenseEntry> Expenses => _store.Expenses.AsReadOnly();

        public bool TrySetBudget(double budget, out string errorMessage)
        {
            if (double.IsNaN(budget) || double.IsInfinity(budget) || budget <= 0)
            {
                errorMessage = "Invalid amount. Please enter a positive number.";
                return false;
            }

            _store.Budget = budget;
            _repository.Save(_store);
            errorMessage = string.Empty;
            return true;
        }

        public static string MapCategoryChoice(string? catChoice)
        {
            return catChoice?.Trim() switch
            {
                "1" => "Food & Drinks",
                "2" => "Bills & Utilities",
                "3" => "Transportation",
                _ => "Entertainment / Others"
            };
        }

        public bool TryAddExpense(string? description, string category, double amount, out string errorMessage)
        {
            string cleanDesc = string.IsNullOrWhiteSpace(description)
                ? "Untitled Expense"
                : description.Trim();

            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
            {
                errorMessage = "Please enter a valid positive number.";
                return false;
            }

            string cleanCategory = Categories.Contains(category)
                ? category
                : "Entertainment / Others";

            _store.Expenses.Add(new ExpenseEntry
            {
                Description = cleanDesc,
                Category = cleanCategory,
                Amount = amount
            });

            _repository.Save(_store);
            errorMessage = string.Empty;
            return true;
        }

        public double CalculateTotalSpent()
        {
            return _store.Expenses.Sum(e => e.Amount);
        }

        public double CalculateRemaining()
        {
            return _store.Budget - CalculateTotalSpent();
        }

        public Dictionary<string, double> GetCategorySummary()
        {
            var summary = new Dictionary<string, double>();
            foreach (string cat in Categories)
            {
                double catTotal = _store.Expenses
                    .Where(e => e.Category == cat)
                    .Sum(e => e.Amount);
                summary[cat] = catTotal;
            }
            return summary;
        }
    }
}