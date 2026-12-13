using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace InteractiveExpenseTracker
{
    public class ExpenseEntry
    {
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = "Entertainment / Others";
        public double Amount { get; set; }
    }

    public class ExpenseStoreModel
    {
        public double Budget { get; set; }
        public List<ExpenseEntry> Expenses { get; set; } = new List<ExpenseEntry>();
    }

    public class ExpenseRepository
    {
        private readonly string _filePath;

        public ExpenseRepository(string fileName = "expenses.json")
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        public ExpenseStoreModel Load()
        {
            if (!File.Exists(_filePath))
            {
                return new ExpenseStoreModel();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<ExpenseStoreModel>(json) ?? new ExpenseStoreModel();
            }
            catch
            {
                return new ExpenseStoreModel();
            }
        }

        public void Save(ExpenseStoreModel model)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(model, options);
            File.WriteAllText(_filePath, json);
        }
    }
}