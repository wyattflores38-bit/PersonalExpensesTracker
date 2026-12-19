using System;
using System.Collections.Generic;
using System.Linq;
using InteractiveExpenseTracker;
using PersonalExpensesDataLayer;

namespace PersonalExpensesBusinessLogic
{
    public class ExpenseTrackerService
    {
        private const double BudgetEpsilon = 0.000001;

        public static readonly string[] Categories = ExpenseManager.Categories;

        public static readonly string[] PaymentMethods =
        {
            "Cash",
            "Credit Card",
            "GCash"
        };

        private readonly ExpenseJsonRepository _jsonRepository;
        private readonly MySqlExpenseRepository _mysqlRepository;
        private readonly List<ExpenseItem> _expenses = new List<ExpenseItem>();
        private double _totalBudget;

        public bool IsDatabaseConnected { get; private set; }
        public string LastDatabaseError { get; private set; } = string.Empty;
        public string DatabaseName => _mysqlRepository.CurrentSettings.Database;
        public double TotalBudget => _totalBudget;
        public IReadOnlyList<ExpenseItem> Expenses => _expenses.AsReadOnly();
        public bool HasData => _expenses.Count > 0 || _totalBudget > 0;

        public ExpenseTrackerService() : this(new ExpenseJsonRepository(), new MySqlExpenseRepository())
        {
        }

        public ExpenseTrackerService(ExpenseJsonRepository jsonRepository, MySqlExpenseRepository? mysqlRepository = null)
        {
            _jsonRepository = jsonRepository ?? throw new ArgumentNullException(nameof(jsonRepository));
            _mysqlRepository = mysqlRepository ?? new MySqlExpenseRepository();
        }

        public DatabaseConnectionInfo GetConnectionInfo()
        {
            DatabaseSettings settings = DatabaseConfig.LoadSettings();
            return new DatabaseConnectionInfo
            {
                IsConnected = IsDatabaseConnected,
                Server = settings.Server,
                Port = settings.Port,
                Database = settings.Database,
                UserId = settings.UserId
            };
        }

        public bool TryConnectAndLoadDatabase(out string errorMessage)
        {
            try
            {
                _mysqlRepository.ReloadSettings();
                _mysqlRepository.EnsureDatabaseAndTables();
                IsDatabaseConnected = true;
                LastDatabaseError = string.Empty;

                _totalBudget = _mysqlRepository.GetBudget();
                _expenses.Clear();
                _expenses.AddRange(_mysqlRepository.GetAllExpenses().Select(ToBusinessModel));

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

        public bool TryReloadFromDatabase(out string errorMessage)
        {
            if (!IsDatabaseConnected)
            {
                return TryConnectAndLoadDatabase(out errorMessage);
            }

            try
            {
                _totalBudget = _mysqlRepository.GetBudget();
                _expenses.Clear();
                _expenses.AddRange(_mysqlRepository.GetAllExpenses().Select(ToBusinessModel));
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                LastDatabaseError = ex.Message;
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool TryAddBudget(string? rawBudgetText, out double addedAmount, out string errorTitle, out string errorMessage)
        {
            addedAmount = 0;

            if (!double.TryParse(rawBudgetText, out double budget) || double.IsNaN(budget) || double.IsInfinity(budget) || budget <= 0)
            {
                errorTitle = "Invalid Input";
                errorMessage = "Please enter a valid positive budget.";
                return false;
            }

            double newTotalBudget = _totalBudget + budget;

            if (IsDatabaseConnected)
            {
                try
                {
                    _mysqlRepository.SaveBudget(newTotalBudget);
                }
                catch (Exception ex)
                {
                    LastDatabaseError = ex.Message;
                    errorTitle = "MySQL Error";
                    errorMessage = "Database operation failed:\n" + ex.Message;
                    return false;
                }
            }

            _totalBudget = newTotalBudget;
            addedAmount = budget;
            errorTitle = string.Empty;
            errorMessage = string.Empty;
            return true;
        }

        public bool TryAddExpense(
            string? rawDescription,
            string? category,
            string? rawAmountText,
            DateTime date,
            string? payment,
            bool recurring,
            out string errorTitle,
            out string errorMessage,
            out string errorField)
        {
            string desc = rawDescription?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(desc))
            {
                errorTitle = "Missing Info";
                errorMessage = "Please enter an expense description.";
                errorField = "Description";
                return false;
            }

            if (!double.TryParse(rawAmountText, out double amount) || double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
            {
                errorTitle = "Invalid Amount";
                errorMessage = "Please enter a valid positive amount.";
                errorField = "Amount";
                return false;
            }

            if (_totalBudget <= 0)
            {
                errorTitle = "No Budget Set";
                errorMessage = "Please set your budget first before adding an expense.";
                errorField = "Budget";
                return false;
            }

            double remaining = GetRemainingBudget();
            if (amount > remaining + BudgetEpsilon)
            {
                errorTitle = "Insufficient Budget";
                errorMessage = $"Not enough budget! Remaining budget is PHP {remaining:N2}, but this expense costs PHP {amount:N2}.";
                errorField = "Amount";
                return false;
            }

            var item = new ExpenseItem
            {
                Id = GetNextLocalId(),
                Date = date.Date,
                Description = desc,
                Category = string.IsNullOrWhiteSpace(category) ? "Others" : category.Trim(),
                Amount = amount,
                Payment = string.IsNullOrWhiteSpace(payment) ? "Cash" : payment.Trim(),
                Recurring = recurring,
                Notes = string.Empty
            };

            if (IsDatabaseConnected)
            {
                try
                {
                    Expense dalEntity = ToDataEntity(item);
                    item.Id = _mysqlRepository.AddExpense(dalEntity);
                }
                catch (Exception ex)
                {
                    LastDatabaseError = ex.Message;
                    errorTitle = "MySQL Error";
                    errorMessage = "Database operation failed:\n" + ex.Message;
                    errorField = string.Empty;
                    return false;
                }
            }

            _expenses.Add(item);
            errorTitle = string.Empty;
            errorMessage = string.Empty;
            errorField = string.Empty;
            return true;
        }

        public bool TryUpdateExpense(
            ExpenseItem target,
            DateTime date,
            string? rawDescription,
            string? category,
            string? rawAmountText,
            string? payment,
            bool recurring,
            string? notes,
            out string errorTitle,
            out string errorMessage,
            out string errorField)
        {
            if (target == null)
            {
                errorTitle = "Edit";
                errorMessage = "Select an expense to edit.";
                errorField = string.Empty;
                return false;
            }

            string desc = rawDescription?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(desc))
            {
                errorTitle = "Missing Info";
                errorMessage = "Description is required.";
                errorField = "Description";
                return false;
            }

            string cleanCategory = category?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(cleanCategory))
            {
                errorTitle = "Invalid Category";
                errorMessage = "Please choose a category.";
                errorField = "Category";
                return false;
            }

            if (!double.TryParse(rawAmountText, out double amount) || double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
            {
                errorTitle = "Invalid Amount";
                errorMessage = "Please enter a valid positive amount.";
                errorField = "Amount";
                return false;
            }

            double maxAllowed = Math.Max(0, GetRemainingBudget() + target.Amount);
            if (amount > maxAllowed + BudgetEpsilon)
            {
                errorTitle = "Insufficient Budget";
                errorMessage = $"Not enough budget! Maximum allowed amount for this expense is PHP {maxAllowed:N2}.";
                errorField = "Amount";
                return false;
            }

            string cleanPayment = payment?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(cleanPayment))
            {
                errorTitle = "Invalid Payment";
                errorMessage = "Please choose a payment method.";
                errorField = "Payment";
                return false;
            }

            var updatedCopy = new ExpenseItem
            {
                Id = target.Id,
                Date = date.Date,
                Description = desc,
                Category = cleanCategory,
                Amount = amount,
                Payment = cleanPayment,
                Recurring = recurring,
                Notes = notes?.Trim() ?? string.Empty
            };

            if (IsDatabaseConnected)
            {
                try
                {
                    _mysqlRepository.UpdateExpense(ToDataEntity(updatedCopy));
                }
                catch (Exception ex)
                {
                    LastDatabaseError = ex.Message;
                    errorTitle = "MySQL Error";
                    errorMessage = "Database operation failed:\n" + ex.Message;
                    errorField = string.Empty;
                    return false;
                }
            }

            target.Date = updatedCopy.Date;
            target.Description = updatedCopy.Description;
            target.Category = updatedCopy.Category;
            target.Amount = updatedCopy.Amount;
            target.Payment = updatedCopy.Payment;
            target.Recurring = updatedCopy.Recurring;
            target.Notes = updatedCopy.Notes;

            errorTitle = string.Empty;
            errorMessage = string.Empty;
            errorField = string.Empty;
            return true;
        }

        public bool TryDeleteExpense(ExpenseItem target, out string errorMessage)
        {
            if (target == null)
            {
                errorMessage = "No expense selected.";
                return false;
            }

            if (IsDatabaseConnected)
            {
                try
                {
                    _mysqlRepository.DeleteExpense(target.Id);
                }
                catch (Exception ex)
                {
                    LastDatabaseError = ex.Message;
                    errorMessage = "Database operation failed:\n" + ex.Message;
                    return false;
                }
            }

            _expenses.Remove(target);
            errorMessage = string.Empty;
            return true;
        }

        public bool TryClearAll(out string errorMessage)
        {
            if (IsDatabaseConnected)
            {
                try
                {
                    _mysqlRepository.ReplaceAll(0, Array.Empty<Expense>());
                }
                catch (Exception ex)
                {
                    LastDatabaseError = ex.Message;
                    errorMessage = "Database operation failed:\n" + ex.Message;
                    return false;
                }
            }

            _expenses.Clear();
            _totalBudget = 0;
            errorMessage = string.Empty;
            return true;
        }

        public bool TryImportFromJson(string filePath, out int importedCount, out string errorMessage)
        {
            importedCount = 0;
            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "File path is required.";
                return false;
            }

            try
            {
                ExpenseDocument loaded = _jsonRepository.LoadFromFile(filePath);
                if (IsDatabaseConnected)
                {
                    _mysqlRepository.ReplaceAll(loaded.Budget, loaded.Expenses);
                }

                _expenses.Clear();
                _expenses.AddRange(loaded.Expenses.Select(ToBusinessModel));
                _totalBudget = loaded.Budget;
                importedCount = _expenses.Count;
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool TryExportToJson(string filePath, out int exportedCount, out string errorMessage)
        {
            exportedCount = 0;
            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "File path is required.";
                return false;
            }

            try
            {
                var doc = new ExpenseDocument
                {
                    Budget = _totalBudget,
                    Expenses = _expenses.Select(ToDataEntity).ToList()
                };

                _jsonRepository.SaveToFile(filePath, doc);
                exportedCount = _expenses.Count;
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public DashboardSummary GetDashboardSummary()
        {
            var summary = new DashboardSummary
            {
                TotalBudget = _totalBudget,
                TotalRecordCount = _expenses.Count
            };

            foreach (ExpenseItem item in _expenses)
            {
                string cat = item.Category?.Trim() ?? "Others";
                double amt = item.Amount;
                summary.TotalSpent += amt;

                switch (cat)
                {
                    case "Food & Drinks":
                    case "Food and Drinks":
                        summary.FoodTotal += amt;
                        break;
                    case "Bills & Utilities":
                    case "Bills and Utilities":
                        summary.BillsTotal += amt;
                        break;
                    case "Transportation":
                        summary.TransportTotal += amt;
                        break;
                    case "Entertainment":
                        summary.EntertainmentTotal += amt;
                        break;
                    case "Gadgets":
                        summary.GadgetsTotal += amt;
                        break;
                    default:
                        summary.OthersTotal += amt;
                        break;
                }
            }

            summary.RemainingBudget = Math.Max(0, summary.TotalBudget - summary.TotalSpent);
            return summary;
        }

        public FilteredExpensesResult GetFilteredExpenses(
            string? selectedCategory,
            string? searchTerm,
            bool useDateRange,
            DateTime fromDate,
            DateTime toDate)
        {
            IEnumerable<ExpenseItem> query = _expenses;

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

            List<ExpenseItem> items = query
                .OrderByDescending(e => e.Date)
                .ThenByDescending(e => e.Id)
                .ToList();

            return new FilteredExpensesResult
            {
                Items = items,
                DisplayedTotal = items.Sum(x => x.Amount),
                TotalRecordCount = _expenses.Count
            };
        }

        private double GetRemainingBudget()
        {
            return _totalBudget - _expenses.Sum(x => x.Amount);
        }

        private int GetNextLocalId()
        {
            return _expenses.Count == 0 ? 1 : _expenses.Max(x => x.Id) + 1;
        }

        private static ExpenseItem ToBusinessModel(Expense entity)
        {
            return new ExpenseItem
            {
                Id = entity.Id,
                Date = entity.Date,
                Description = entity.Description,
                Category = entity.Category,
                Amount = entity.Amount,
                Payment = entity.Payment,
                Recurring = entity.Recurring,
                Notes = entity.Notes
            };
        }

        private static Expense ToDataEntity(ExpenseItem item)
        {
            return new Expense
            {
                Id = item.Id,
                Date = item.Date,
                Description = item.Description,
                Category = item.Category,
                Amount = item.Amount,
                Payment = item.Payment,
                Recurring = item.Recurring,
                Notes = item.Notes
            };
        }
    }
}
