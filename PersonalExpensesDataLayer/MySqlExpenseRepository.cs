using System;
using System.Collections.Generic;
using MySqlConnector;

namespace PersonalExpensesDataLayer
{
    public class MySqlExpenseRepository
    {
        private DatabaseSettings _settings;

        public MySqlExpenseRepository() : this(DatabaseConfig.LoadSettings())
        {
        }

        public MySqlExpenseRepository(DatabaseSettings settings)
        {
            _settings = settings ?? new DatabaseSettings();
        }

        public DatabaseSettings CurrentSettings => _settings;

        public void ReloadSettings()
        {
            _settings = DatabaseConfig.LoadSettings();
        }

        public void EnsureDatabaseAndTables()
        {
            string safeDbName = _settings.Database.Replace("`", string.Empty);

            using (var serverConn = new MySqlConnection(DatabaseConfig.BuildServerConnectionString(_settings)))
            {
                serverConn.Open();
                using var createDbCmd = new MySqlCommand(
                    $"CREATE DATABASE IF NOT EXISTS `{safeDbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
                    serverConn);
                createDbCmd.ExecuteNonQuery();
            }

            using (var dbConn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings)))
            {
                dbConn.Open();

                const string createBudgetTableSql = @"
CREATE TABLE IF NOT EXISTS budget_settings (
    id INT PRIMARY KEY,
    total_budget DOUBLE NOT NULL DEFAULT 0,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
INSERT IGNORE INTO budget_settings (id, total_budget) VALUES (1, 0);";

                using (var cmd = new MySqlCommand(createBudgetTableSql, dbConn))
                {
                    cmd.ExecuteNonQuery();
                }

                const string createExpensesTableSql = @"
CREATE TABLE IF NOT EXISTS expenses (
    id INT AUTO_INCREMENT PRIMARY KEY,
    expense_date DATE NOT NULL,
    description VARCHAR(255) NOT NULL,
    category VARCHAR(100) NOT NULL,
    amount DOUBLE NOT NULL,
    payment VARCHAR(50) NOT NULL DEFAULT 'Cash',
    recurring TINYINT(1) NOT NULL DEFAULT 0,
    notes TEXT NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);";

                using (var cmd = new MySqlCommand(createExpensesTableSql, dbConn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public double GetBudget()
        {
            using var conn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings));
            conn.Open();

            using var cmd = new MySqlCommand("SELECT total_budget FROM budget_settings WHERE id = 1;", conn);
            object? result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToDouble(result);
        }

        public void SaveBudget(double totalBudget)
        {
            using var conn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings));
            conn.Open();

            const string sql = @"
INSERT INTO budget_settings (id, total_budget)
VALUES (1, @total_budget)
ON DUPLICATE KEY UPDATE total_budget = @total_budget;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@total_budget", totalBudget);
            cmd.ExecuteNonQuery();
        }

        public List<Expense> GetAllExpenses()
        {
            var list = new List<Expense>();
            using var conn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings));
            conn.Open();

            const string sql = @"
SELECT id, expense_date, description, category, amount, payment, recurring, notes
FROM expenses
ORDER BY expense_date DESC, id DESC;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Expense
                {
                    Id = reader.GetInt32("id"),
                    Date = reader.GetDateTime("expense_date"),
                    Description = reader.GetString("description"),
                    Category = reader.GetString("category"),
                    Amount = reader.GetDouble("amount"),
                    Payment = reader.GetString("payment"),
                    Recurring = reader.GetBoolean("recurring"),
                    Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? string.Empty : reader.GetString("notes")
                });
            }

            return list;
        }

        public int AddExpense(Expense expense)
        {
            using var conn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings));
            conn.Open();

            const string sql = @"
INSERT INTO expenses (expense_date, description, category, amount, payment, recurring, notes)
VALUES (@expense_date, @description, @category, @amount, @payment, @recurring, @notes);
SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@expense_date", expense.Date.Date);
            cmd.Parameters.AddWithValue("@description", expense.Description);
            cmd.Parameters.AddWithValue("@category", expense.Category);
            cmd.Parameters.AddWithValue("@amount", expense.Amount);
            cmd.Parameters.AddWithValue("@payment", expense.Payment);
            cmd.Parameters.AddWithValue("@recurring", expense.Recurring ? 1 : 0);
            cmd.Parameters.AddWithValue("@notes", expense.Notes ?? string.Empty);

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            expense.Id = newId;
            return newId;
        }

        public void UpdateExpense(Expense expense)
        {
            using var conn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings));
            conn.Open();

            const string sql = @"
UPDATE expenses
SET expense_date = @expense_date,
    description = @description,
    category = @category,
    amount = @amount,
    payment = @payment,
    recurring = @recurring,
    notes = @notes
WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", expense.Id);
            cmd.Parameters.AddWithValue("@expense_date", expense.Date.Date);
            cmd.Parameters.AddWithValue("@description", expense.Description);
            cmd.Parameters.AddWithValue("@category", expense.Category);
            cmd.Parameters.AddWithValue("@amount", expense.Amount);
            cmd.Parameters.AddWithValue("@payment", expense.Payment);
            cmd.Parameters.AddWithValue("@recurring", expense.Recurring ? 1 : 0);
            cmd.Parameters.AddWithValue("@notes", expense.Notes ?? string.Empty);
            cmd.ExecuteNonQuery();
        }

        public void DeleteExpense(int id)
        {
            using var conn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings));
            conn.Open();

            using var cmd = new MySqlCommand("DELETE FROM expenses WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void ReplaceAll(double totalBudget, IEnumerable<Expense> expenses)
        {
            using var conn = new MySqlConnection(DatabaseConfig.BuildDatabaseConnectionString(_settings));
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                const string budgetSql = @"
INSERT INTO budget_settings (id, total_budget)
VALUES (1, @total_budget)
ON DUPLICATE KEY UPDATE total_budget = @total_budget;";

                using (var budgetCmd = new MySqlCommand(budgetSql, conn, tx))
                {
                    budgetCmd.Parameters.AddWithValue("@total_budget", totalBudget);
                    budgetCmd.ExecuteNonQuery();
                }

                using (var clearCmd = new MySqlCommand("DELETE FROM expenses;", conn, tx))
                {
                    clearCmd.ExecuteNonQuery();
                }

                const string insertSql = @"
INSERT INTO expenses (expense_date, description, category, amount, payment, recurring, notes)
VALUES (@expense_date, @description, @category, @amount, @payment, @recurring, @notes);
SELECT LAST_INSERT_ID();";

                foreach (Expense expense in expenses)
                {
                    using var insertCmd = new MySqlCommand(insertSql, conn, tx);
                    insertCmd.Parameters.AddWithValue("@expense_date", expense.Date.Date);
                    insertCmd.Parameters.AddWithValue("@description", expense.Description);
                    insertCmd.Parameters.AddWithValue("@category", expense.Category);
                    insertCmd.Parameters.AddWithValue("@amount", expense.Amount);
                    insertCmd.Parameters.AddWithValue("@payment", expense.Payment);
                    insertCmd.Parameters.AddWithValue("@recurring", expense.Recurring ? 1 : 0);
                    insertCmd.Parameters.AddWithValue("@notes", expense.Notes ?? string.Empty);
                    expense.Id = Convert.ToInt32(insertCmd.ExecuteScalar());
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}

