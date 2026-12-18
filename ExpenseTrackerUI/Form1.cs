using PersonalExpensesBusinessLogic;
using PersonalExpensesDataLayer;

namespace ExpenseTrackerUI
{
    public partial class Form1 : Form
    {
        private double totalBudget = 0;
        private readonly List<Expense> _expenses = new List<Expense>();
        private readonly ExpenseTrackerService _service = new ExpenseTrackerService();
        private string? _currentFilePath = null;
        private bool _isDirty = false;
        private readonly string _baseTitle;

        public Form1()
        {
            InitializeComponent();
            _baseTitle = string.IsNullOrWhiteSpace(Text) ? "Personal Expense Tracker" : Text;
            SetupGrid();
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
            if (cmbPayment.Items.Count > 0)
                cmbPayment.SelectedIndex = 0;

            InitializeToolbarAndFilters();
        }

        private void SetupGrid()
        {
            dgvExpenses.Columns.Add("Date", "Date");
            dgvExpenses.Columns.Add("Description", "Description");
            dgvExpenses.Columns.Add("Category", "Category");
            dgvExpenses.Columns.Add("Amount", "Amount");
            dgvExpenses.Columns.Add("Payment", "Payment");
            dgvExpenses.Columns.Add("Recurring", "Recurring");
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void InitializeToolbarAndFilters()
        {
            dtpExpenseDate.Value = DateTime.Today;

            cboFilterCategory.Items.Clear();
            cboFilterCategory.Items.Add("All");
            cboFilterCategory.Items.AddRange(ExpenseTrackerService.Categories);
            cboFilterCategory.SelectedIndex = 0;

            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
            dtpFrom.Enabled = false;
            dtpTo.Enabled = false;

            mnuNew.Click += NewFile;
            mnuOpen.Click += OpenFile;
            mnuSave.Click += SaveFile;
            mnuExit.Click += (s, e) => Close();

            mnuEdit.Click += EditExpenseDialog;
            mnuDelete.Click += DeleteExpenseWithConfirm;
            mnuReconnectDb.Click += (s, e) => ConnectAndLoadFromDatabase(showFeedback: true);
            mnuReloadDb.Click += ReloadFromDatabase;
            mnuDbInfo.Click += ShowDatabaseInfo;
            mnuAbout.Click += ShowAbout;

            Load += Form1_Load;

            tsbEdit.Click += EditExpenseDialog;
            tsbDelete.Click += DeleteExpenseWithConfirm;

            cboFilterCategory.SelectedIndexChanged += (s, e) => RefreshGrid();
            txtSearch.TextChanged += (s, e) => RefreshGrid();
            chkDateRange.CheckedChanged += (s, e) =>
            {
                dtpFrom.Enabled = chkDateRange.Checked;
                dtpTo.Enabled = chkDateRange.Checked;
                RefreshGrid();
            };
            dtpFrom.ValueChanged += (s, e) => { if (chkDateRange.Checked) RefreshGrid(); };
            dtpTo.ValueChanged += (s, e) => { if (chkDateRange.Checked) RefreshGrid(); };

            dgvExpenses.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditExpenseDialog(s, EventArgs.Empty);
            };

            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;
            tmrClock.Start();

            UpdateClock();
            UpdateTitle();
            RefreshGrid();
            UpdateDashboard();
            tslStatus.Text = "Ready";
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            ConnectAndLoadFromDatabase(showFeedback: false);
        }

        private void ConnectAndLoadFromDatabase(bool showFeedback)
        {
            if (_service.TryInitializeDatabase(out string error))
            {
                try
                {
                    ExpenseDocument doc = _service.LoadFromDatabase();
                    _expenses.Clear();
                    _expenses.AddRange(doc.Expenses);
                    totalBudget = doc.Budget;
                    _isDirty = false;

                    RefreshGrid();
                    UpdateDashboard();
                    UpdateTitle();
                    tslStatus.Text = $"MySQL connected ({_service.DatabaseName}).";

                    if (showFeedback)
                    {
                        MessageBox.Show(
                            $"Connected to MySQL database \"{_service.DatabaseName}\" and loaded {_expenses.Count} record(s).",
                            "MySQL Connected",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    tslStatus.Text = "MySQL load failed.";
                    if (showFeedback)
                    {
                        MessageBox.Show("Connected to MySQL, but failed to load data:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                tslStatus.Text = "MySQL offline (Start MySQL in XAMPP; JSON still available).";
                if (showFeedback)
                {
                    MessageBox.Show(
                        "Could not connect to MySQL.\n\nMake sure MySQL is started in XAMPP (or MySQL Server is running on localhost:3306).\n\nDetails:\n" + error,
                        "MySQL Offline",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void ReloadFromDatabase(object? sender, EventArgs e)
        {
            if (!_service.IsDatabaseConnected)
            {
                ConnectAndLoadFromDatabase(showFeedback: true);
                return;
            }

            try
            {
                ExpenseDocument doc = _service.LoadFromDatabase();
                _expenses.Clear();
                _expenses.AddRange(doc.Expenses);
                totalBudget = doc.Budget;
                _isDirty = false;

                RefreshGrid();
                UpdateDashboard();
                UpdateTitle();
                tslStatus.Text = $"Reloaded {_expenses.Count} record(s) from MySQL.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reload from MySQL:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDatabaseInfo(object? sender, EventArgs e)
        {
            DatabaseSettings settings = DatabaseConfig.LoadSettings();
            string status = _service.IsDatabaseConnected ? "Connected" : "Offline";
            string details =
                $"Status: {status}\n" +
                $"Server: {settings.Server}:{settings.Port}\n" +
                $"Database: {settings.Database}\n" +
                $"User: {settings.UserId}\n\n" +
                "To run with XAMPP:\n" +
                "1. Open XAMPP Control Panel\n" +
                "2. Click Start on MySQL\n" +
                "3. Click Database -> Reconnect MySQL";

            MessageBox.Show(details, "MySQL Connection Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool TrySyncToDatabase(Action dbAction)
        {
            if (!_service.IsDatabaseConnected) return true;

            try
            {
                dbAction();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database operation failed:\n" + ex.Message,
                    "MySQL Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                tslStatus.Text = "MySQL error (check XAMPP).";
                return false;
            }
        }

        private void btnSetBudget_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtBudget.Text, out double budget) && !double.IsNaN(budget) && !double.IsInfinity(budget) && budget > 0)
            {
                double newTotalBudget = totalBudget + budget;
                if (!TrySyncToDatabase(() => _service.SaveBudgetToDatabase(newTotalBudget))) return;

                totalBudget = newTotalBudget;
                txtBudget.Clear();
                MarkDirty();
                UpdateDashboard();
                tslStatus.Text = _service.IsDatabaseConnected
                    ? $"Added PHP {budget:N2} to budget (saved to MySQL)."
                    : $"Added PHP {budget:N2} to budget.";
            }
            else
            {
                MessageBox.Show("Please enter a valid positive budget.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            string desc = txtDescription.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString() ?? "Others";
            string payment = cmbPayment.SelectedItem?.ToString() ?? "Cash";

            if (string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("Please enter an expense description.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtAmount.Text, out double amount) || double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid positive amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (totalBudget <= 0)
            {
                MessageBox.Show(
                    "Please set your budget first before adding an expense.",
                    "No Budget Set",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtBudget.Focus();
                return;
            }

            double remaining = GetRemainingBudget();
            if (amount > remaining + 0.000001)
            {
                MessageBox.Show(
                    $"Not enough budget! Remaining budget is PHP {remaining:N2}, but this expense costs PHP {amount:N2}.",
                    "Insufficient Budget",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            var expense = new Expense
            {
                Id = GetNextId(),
                Date = dtpExpenseDate.Value.Date,
                Description = desc,
                Category = category,
                Amount = amount,
                Payment = payment,
                Recurring = chkExpenseRecurring.Checked
            };

            if (!TrySyncToDatabase(() => _service.AddExpenseToDatabase(expense))) return;

            _expenses.Add(expense);

            txtDescription.Clear();
            txtAmount.Clear();
            chkExpenseRecurring.Checked = false;
            txtDescription.Focus();

            MarkDirty();
            RefreshGrid();
            UpdateDashboard();
            tslStatus.Text = _service.IsDatabaseConnected
                ? "Expense added (saved to MySQL)."
                : "Expense added.";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Expense? selected = GetSelectedExpense();
            if (selected != null)
            {
                if (!TrySyncToDatabase(() => _service.DeleteExpenseFromDatabase(selected.Id))) return;

                _expenses.Remove(selected);
                MarkDirty();
                RefreshGrid();
                UpdateDashboard();
                tslStatus.Text = _service.IsDatabaseConnected
                    ? "Expense deleted (synced to MySQL)."
                    : "Expense deleted.";
            }
            else
            {
                MessageBox.Show("Select a row to delete first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateDashboard()
        {
            double totalSpent = 0;
            double foodTotal = 0;
            double billsTotal = 0;
            double transportTotal = 0;
            double entertainmentTotal = 0;
            double gadgetsTotal = 0;
            double othersTotal = 0;

            foreach (Expense item in _expenses)
            {
                string cat = item.Category?.Trim() ?? "Others";
                double amt = item.Amount;
                totalSpent += amt;

                switch (cat)
                {
                    case "Food & Drinks":
                    case "Food and Drinks":
                        foodTotal += amt;
                        break;
                    case "Bills & Utilities":
                    case "Bills and Utilities":
                        billsTotal += amt;
                        break;
                    case "Transportation":
                        transportTotal += amt;
                        break;
                    case "Entertainment":
                        entertainmentTotal += amt;
                        break;
                    case "Gadgets":
                        gadgetsTotal += amt;
                        break;
                    default:
                        othersTotal += amt;
                        break;
                }
            }

            double remaining = Math.Max(0, totalBudget - totalSpent);

            lblBudget.Text = $"Budget: PHP {totalBudget:N2}";
            lblTotalSpent.Text = $"Total Spent: PHP {totalSpent:N2}";
            lblRemaining.Text = $"Remaining: PHP {remaining:N2}";
            lblRemaining.ForeColor = Color.DarkGreen;

            lblFoodTotal.Text = $"Food and Drinks: PHP {foodTotal:N2}";
            lblBillsTotal.Text = $"Bills and Utilities: PHP {billsTotal:N2}";
            lblTransportTotal.Text = $"Transportation: PHP {transportTotal:N2}";
            lblEntertainmentTotal.Text = $"Entertainment: PHP {entertainmentTotal:N2}";
            lblGadgetsTotal.Text = $"Gadgets: PHP {gadgetsTotal:N2}";
            lblOthersTotal.Text = $"Others: PHP {othersTotal:N2}";
        }

        private void RefreshGrid()
        {
            string selectedCategory = cboFilterCategory.SelectedItem?.ToString() ?? "All";
            string searchTerm = txtSearch.Text;

            List<Expense> shown = _service.FilterExpenses(
                _expenses,
                selectedCategory,
                searchTerm,
                chkDateRange.Checked,
                dtpFrom.Value.Date,
                dtpTo.Value.Date);

            dgvExpenses.Rows.Clear();
            double shownTotal = 0;

            foreach (Expense item in shown)
            {
                int rowIndex = dgvExpenses.Rows.Add(
                    item.Date.ToString("MM/dd/yyyy"),
                    item.Description,
                    item.Category,
                    item.Amount.ToString("N2"),
                    item.Payment,
                    item.Recurring ? "Yes" : "No");

                dgvExpenses.Rows[rowIndex].Tag = item;
                shownTotal += item.Amount;
            }

            lblDisplayedTotal.Text = $"Displayed: {shown.Count} | Total: PHP {shownTotal:N2}";
            tslRecords.Text = $"Records: {_expenses.Count}";
        }

        private void EditExpenseDialog(object? sender, EventArgs e)
        {
            Expense? selected = GetSelectedExpense();
            if (selected == null)
            {
                MessageBox.Show("Select an expense to edit.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double maxAllowedAmount = Math.Max(0, GetRemainingBudget() + selected.Amount);
            using var dialog = new EditExpenseForm(selected, maxAllowedAmount);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            if (!TrySyncToDatabase(() => _service.UpdateExpenseInDatabase(selected))) return;

            MarkDirty();
            RefreshGrid();
            UpdateDashboard();
            tslStatus.Text = _service.IsDatabaseConnected
                ? "Expense updated (saved to MySQL)."
                : "Expense updated.";
        }

        private void DeleteExpenseWithConfirm(object? sender, EventArgs e)
        {
            Expense? selected = GetSelectedExpense();
            if (selected == null)
            {
                MessageBox.Show("Select an expense to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                $"Delete \"{selected.Description}\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            if (!TrySyncToDatabase(() => _service.DeleteExpenseFromDatabase(selected.Id))) return;

            _expenses.Remove(selected);
            MarkDirty();
            RefreshGrid();
            UpdateDashboard();
            tslStatus.Text = _service.IsDatabaseConnected
                ? "Expense deleted (synced to MySQL)."
                : "Expense deleted.";
        }

        private void NewFile(object? sender, EventArgs e)
        {
            if (!ConfirmSaveIfDirty()) return;

            if (_service.IsDatabaseConnected && (_expenses.Count > 0 || totalBudget > 0))
            {
                DialogResult confirmClear = MessageBox.Show(
                    "Start fresh? This will also clear your current budget and expenses in MySQL.",
                    "Confirm Clear",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (confirmClear != DialogResult.Yes) return;
            }

            if (!TrySyncToDatabase(() => _service.SyncDocumentToDatabase(new ExpenseDocument()))) return;

            _expenses.Clear();
            totalBudget = 0;
            txtBudget.Clear();
            txtDescription.Clear();
            txtAmount.Clear();
            dtpExpenseDate.Value = DateTime.Today;
            if (cmbPayment.Items.Count > 0) cmbPayment.SelectedIndex = 0;
            chkExpenseRecurring.Checked = false;
            txtSearch.Clear();
            cboFilterCategory.SelectedIndex = 0;
            chkDateRange.Checked = false;
            _currentFilePath = null;
            _isDirty = false;

            RefreshGrid();
            UpdateDashboard();
            UpdateTitle();
            tslStatus.Text = _service.IsDatabaseConnected
                ? "Cleared MySQL data and started fresh."
                : "New file created.";
        }

        private void OpenFile(object? sender, EventArgs e)
        {
            if (!ConfirmSaveIfDirty()) return;

            using OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                ExpenseDocument loaded = _service.LoadDocument(dialog.FileName);
                if (!TrySyncToDatabase(() => _service.SyncDocumentToDatabase(loaded))) return;

                _expenses.Clear();
                _expenses.AddRange(loaded.Expenses);
                totalBudget = loaded.Budget;
                txtBudget.Clear();

                _currentFilePath = dialog.FileName;
                _isDirty = false;

                RefreshGrid();
                UpdateDashboard();
                UpdateTitle();
                tslStatus.Text = _service.IsDatabaseConnected
                    ? $"Imported {loaded.Expenses.Count} record(s) from {Path.GetFileName(dialog.FileName)} into MySQL."
                    : $"Opened {loaded.Expenses.Count} record(s) from {Path.GetFileName(dialog.FileName)}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not open the file.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SaveFile(object? sender, EventArgs e)
        {
            SaveToCurrent();
        }

        private bool SaveToCurrent()
        {
            if (_currentFilePath == null)
            {
                return SaveAs();
            }

            return WriteFile(_currentFilePath);
        }

        private bool SaveAs()
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = "expenses.json"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return false;

            return WriteFile(dialog.FileName);
        }

        private bool WriteFile(string path)
        {
            try
            {
                var doc = new ExpenseDocument
                {
                    Budget = totalBudget,
                    Expenses = new List<Expense>(_expenses)
                };

                _service.SaveDocument(path, doc);

                _currentFilePath = path;
                _isDirty = false;
                UpdateTitle();
                tslStatus.Text = $"Saved {_expenses.Count} record(s) to {Path.GetFileName(path)}.";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save the file.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ConfirmSaveIfDirty()
        {
            if (!_isDirty) return true;

            DialogResult answer = MessageBox.Show(
                "You have unsaved changes. Save them first?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes) return SaveToCurrent();
            if (answer == DialogResult.No) return true;
            return false;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!ConfirmSaveIfDirty())
            {
                e.Cancel = true;
            }
        }

        private void ShowAbout(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Personal Expense Tracker\nSave and load your expenses in JSON format.",
                "About",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private Expense? GetSelectedExpense()
        {
            DataGridViewRow? row = dgvExpenses.SelectedRows.Count > 0
                ? dgvExpenses.SelectedRows[0]
                : dgvExpenses.CurrentRow;

            return row?.Tag as Expense;
        }

        private double GetRemainingBudget()
        {
            return totalBudget - _expenses.Sum(x => x.Amount);
        }

        private int GetNextId()
        {
            return _expenses.Count == 0 ? 1 : _expenses.Max(x => x.Id) + 1;
        }

        private void MarkDirty()
        {
            if (!_service.IsDatabaseConnected || _currentFilePath != null)
            {
                _isDirty = true;
            }
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            string dirty = _isDirty ? "*" : string.Empty;
            Text = _currentFilePath == null
                ? $"{_baseTitle}{dirty}"
                : $"{_baseTitle} - {Path.GetFileName(_currentFilePath)}{dirty}";
        }

        private void tmrClock_Tick(object? sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            tslClock.Text = DateTime.Now.ToString("MMM dd, yyyy  hh:mm:ss tt");
        }
    }
}
