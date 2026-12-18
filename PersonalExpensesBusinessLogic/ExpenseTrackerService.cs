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

        private readonly ExpenseJsonRepository _jsonRepository;
        private readonly MySqlExpenseRepository _mysqlRepository;

        public bool IsDatabaseConnected { get; private set; }
        public string LastDatabaseError { get; private set; } = string.Empty;
        public string DatabaseName => _mysqlRepository.CurrentSettings.Database;

        public ExpenseTrackerService() : this(new ExpenseJsonRepository(), new MySqlExpenseRepository())
        {
        }

        public ExpenseTrackerService(ExpenseJsonRepository jsonRepository, MySqlExpenseRepository? mysqlRepository = null)
        {
            _jsonRepository = jsonRepository ?? throw new ArgumentNullException(nameof(jsonRepository));
            _mysqlRepository = mysqlRepository ?? new MySqlExpenseRepository();
        }

        public bool TryInitializeDatabase(out string errorMessage)
        {
            try
            {
                _mysqlRepository.ReloadSettings();
                _mysqlRepository.EnsureDatabaseAndTables();
                IsDatabaseConnected = true;
                LastDatabaseError = string.Empty;
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                IsDatabaseConnected = false;
                LastDatabaseError = ex.Message;
                errorMessage = ex.Message;
                return false;
            }
        }

        public ExpenseDocument LoadFromDatabase()
        {
            return new ExpenseDocument
            {
                Budget = _mysqlRepository.GetBudget(),
                Expenses = _mysqlRepository.GetAllExpenses()
            };
        }

        public void SaveBudgetToDatabase(double totalBudget)
        {
            if (!IsDatabaseConnected) return;
            _mysqlRepository.SaveBudget(totalBudget);
        }

        public void AddExpenseToDatabase(Expense expense)
        {
            if (!IsDatabaseConnected) return;
            _mysqlRepository.AddExpense(expense);
        }

        public void UpdateExpenseInDatabase(Expense expense)
        {
            if (!IsDatabaseConnected) return;
            _mysqlRepository.UpdateExpense(expense);
        }

        public void DeleteExpenseFromDatabase(int expenseId)
        {
            if (!IsDatabaseConnected) return;
            _mysqlRepository.DeleteExpense(expenseId);
        }

        public void SyncDocumentToDatabase(ExpenseDocument document)
        {
            if (!IsDatabaseConnected) return;
            _mysqlRepository.ReplaceAll(document.Budget, document.Expenses);
        }

        public ExpenseDocument LoadDocument(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path is required.", nameof(filePath));
            }

            return _jsonRepository.LoadFromFile(filePath);
        }

        public void SaveDocument(string filePath, ExpenseDocument document)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path is required.", nameof(filePath));
            }

            _jsonRepository.SaveToFile(filePath, document ?? new ExpenseDocument());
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
