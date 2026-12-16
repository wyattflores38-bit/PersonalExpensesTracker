using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PersonalExpensesDataLayer
{
    public class Expense
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = "Food & Drinks";
        public double Amount { get; set; }
        public string Payment { get; set; } = "Cash";
        public bool Recurring { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class ExpenseDocument
    {
        public double Budget { get; set; }
        public List<Expense> Expenses { get; set; } = new List<Expense>();
    }

    public class ExpenseJsonRepository
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public ExpenseDocument LoadFromFile(string filePath)
        {
            string json = File.ReadAllText(filePath).Trim();
            if (string.IsNullOrWhiteSpace(json))
            {
                return new ExpenseDocument();
            }

            ExpenseDocument doc;
            if (json.StartsWith("["))
            {
                var list = JsonSerializer.Deserialize<List<Expense>>(json, JsonOptions) ?? new List<Expense>();
                doc = new ExpenseDocument { Expenses = list };
            }
            else
            {
                doc = JsonSerializer.Deserialize<ExpenseDocument>(json, JsonOptions) ?? new ExpenseDocument();
            }

            for (int i = 0; i < doc.Expenses.Count; i++)
            {
                Expense item = doc.Expenses[i];
                if (item.Id <= 0) item.Id = i + 1;
                if (item.Date == default) item.Date = DateTime.Today;
                if (string.IsNullOrWhiteSpace(item.Payment)) item.Payment = "Cash";
                if (string.IsNullOrWhiteSpace(item.Category)) item.Category = "Others";
            }

            return doc;
        }

        public void SaveToFile(string filePath, ExpenseDocument document)
        {
            string json = JsonSerializer.Serialize(document, JsonOptions);
            File.WriteAllText(filePath, json);
        }
    }
}

