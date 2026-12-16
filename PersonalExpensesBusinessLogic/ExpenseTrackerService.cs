using System;
using System.Collections.Generic;
using System.Linq;
using InteractiveExpenseTracker;
using PersonalExpensesDataLayer;

namespace PersonalExpensesBusinessLogic
{
    public class ExpenseTrackerService
    {
        public static readonly string[] Categories = ExpenseManager.Categories;

        public static readonly string[] PaymentMethods =
        {
            "Cash",
            "Credit Card",
            "GCash"
        };

        private readonly ExpenseJsonRepository _repository;

        public ExpenseTrackerService() : this(new ExpenseJsonRepository())
        {
        }

        public ExpenseTrackerService(ExpenseJsonRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public ExpenseDocument LoadDocument(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path is required.", nameof(filePath));
            }

            return _repository.LoadFromFile(filePath);
        }

        public void SaveDocument(string filePath, ExpenseDocument document)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path is required.", nameof(filePath));
            }

            _repository.SaveToFile(filePath, document ?? new ExpenseDocument());
        }

        public List<Expense> FilterExpenses(
            IEnumerable<Expense> expenses,
            string? selectedCategory,
            string? searchTerm,
            bool useDateRange,
            DateTime fromDate,
            DateTime toDate)
        {
            IEnumerable<Expense> query = expenses;

            if (!string.IsNullOrWhiteSpace(selectedCategory) &&
                !string.Equals(selectedCategory, "All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => string.Equals(e.Category, selectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            string term = searchTerm?.Trim() ?? string.Empty;
            if (term.Length > 0)
            {
                query = query.Where(e =>
                    e.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    e.Notes.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (useDateRange)
            {
                DateTime start = fromDate.Date;
                DateTime end = toDate.Date;
                if (start > end)
                {
                    (start, end) = (end, start);
                }

                query = query.Where(e => e.Date.Date >= start && e.Date.Date <= end);
            }

            return query.OrderByDescending(e => e.Date).ThenByDescending(e => e.Id).ToList();
        }
    }
}

