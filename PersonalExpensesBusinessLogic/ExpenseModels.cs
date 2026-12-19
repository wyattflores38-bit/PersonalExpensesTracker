using System;
using System.Collections.Generic;

namespace PersonalExpensesBusinessLogic
{
    public class ExpenseItem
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

    public class DashboardSummary
    {
        public double TotalBudget { get; set; }
        public double TotalSpent { get; set; }
        public double RemainingBudget { get; set; }
        public double FoodTotal { get; set; }
        public double BillsTotal { get; set; }
        public double TransportTotal { get; set; }
        public double EntertainmentTotal { get; set; }
        public double GadgetsTotal { get; set; }
        public double OthersTotal { get; set; }
        public int TotalRecordCount { get; set; }
    }

    public class FilteredExpensesResult
    {
        public List<ExpenseItem> Items { get; set; } = new List<ExpenseItem>();
        public int DisplayedCount => Items.Count;
        public double DisplayedTotal { get; set; }
        public int TotalRecordCount { get; set; }
    }

    public class DatabaseConnectionInfo
    {
        public bool IsConnected { get; set; }
        public string Server { get; set; } = "localhost";
        public uint Port { get; set; } = 3306;
        public string Database { get; set; } = "personal_expenses_db";
        public string UserId { get; set; } = "root";
    }
}

