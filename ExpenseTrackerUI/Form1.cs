using PersonalExpensesBusinessLogic;

namespace ExpenseTrackerUI
{
    public partial class Form1 : Form
    {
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
            if (_service.TryConnectAndLoadDatabase(out string error))
            {
                _isDirty = false;
                RefreshGrid();
                UpdateDashboard();
                UpdateTitle();
                tslStatus.Text = $"MySQL connected ({_service.DatabaseName}).";

                if (showFeedback)
                {
                    MessageBox.Show(
                        $"Connected to MySQL database \"{_service.DatabaseName}\" and loaded {_service.Expenses.Count} record(s).",
                        "MySQL Connected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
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

            if (!_service.TryReloadFromDatabase(out string error))
            {
                MessageBox.Show("Could not reload from MySQL:\n" + error, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _isDirty = false;
            RefreshGrid();
            UpdateDashboard();
            UpdateTitle();
            tslStatus.Text = $"Reloaded {_service.Expenses.Count} record(s) from MySQL.";
        }

        private void ShowDatabaseInfo(object? sender, EventArgs e)
        {
            DatabaseConnectionInfo info = _service.GetConnectionInfo();
            string status = info.IsConnected ? "Connected" : "Offline";
            string details =
                $"Status: {status}\n" +
                $"Server: {info.Server}:{info.Port}\n" +
                $"Database: {info.Database}\n" +
                $"User: {info.UserId}\n\n" +
                "To run with XAMPP:\n" +
                "1. Open XAMPP Control Panel\n" +
                "2. Click Start on MySQL\n" +
                "3. Click Database -> Reconnect MySQL";

            MessageBox.Show(details, "MySQL Connection Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSetBudget_Click(object sender, EventArgs e)
        {
            if (!_service.TryAddBudget(txtBudget.Text, out double addedAmount, out string errorTitle, out string errorMessage))
            {
                MessageBoxIcon icon = errorTitle == "MySQL Error" ? MessageBoxIcon.Error : MessageBoxIcon.Warning;
                MessageBox.Show(errorMessage, errorTitle, MessageBoxButtons.OK, icon);
                if (errorTitle == "MySQL Error") tslStatus.Text = "MySQL error (check XAMPP).";
                return;
            }

            txtBudget.Clear();
            MarkDirty();
            UpdateDashboard();
            tslStatus.Text = _service.IsDatabaseConnected
                ? $"Added PHP {addedAmount:N2} to budget (saved to MySQL)."
                : $"Added PHP {addedAmount:N2} to budget.";
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            bool added = _service.TryAddExpense(
                txtDescription.Text,
                cmbCategory.SelectedItem?.ToString(),
                txtAmount.Text,
                dtpExpenseDate.Value.Date,
                cmbPayment.SelectedItem?.ToString(),
                chkExpenseRecurring.Checked,
                out string errorTitle,
                out string errorMessage,
                out string errorField);

            if (!added)
            {
                MessageBoxIcon icon = errorTitle == "MySQL Error" ? MessageBoxIcon.Error : MessageBoxIcon.Warning;
                MessageBox.Show(errorMessage, errorTitle, MessageBoxButtons.OK, icon);
                if (errorTitle == "MySQL Error") tslStatus.Text = "MySQL error (check XAMPP).";

                if (errorField == "Budget") txtBudget.Focus();
                else if (errorField == "Amount") txtAmount.Focus();
                else if (errorField == "Description") txtDescription.Focus();
                return;
            }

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
            ExpenseItem? selected = GetSelectedExpense();
            if (selected == null)
            {
                MessageBox.Show("Select a row to delete first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!_service.TryDeleteExpense(selected, out string error))
            {
                MessageBox.Show(error, "MySQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tslStatus.Text = "MySQL error (check XAMPP).";
                return;
            }

            MarkDirty();
            RefreshGrid();
            UpdateDashboard();
            tslStatus.Text = _service.IsDatabaseConnected
                ? "Expense deleted (synced to MySQL)."
                : "Expense deleted.";
        }

        private void UpdateDashboard()
        {
            DashboardSummary summary = _service.GetDashboardSummary();

            lblBudget.Text = $"Budget: PHP {summary.TotalBudget:N2}";
            lblTotalSpent.Text = $"Total Spent: PHP {summary.TotalSpent:N2}";
            lblRemaining.Text = $"Remaining: PHP {summary.RemainingBudget:N2}";
            lblRemaining.ForeColor = Color.DarkGreen;

            lblFoodTotal.Text = $"Food and Drinks: PHP {summary.FoodTotal:N2}";
            lblBillsTotal.Text = $"Bills and Utilities: PHP {summary.BillsTotal:N2}";
            lblTransportTotal.Text = $"Transportation: PHP {summary.TransportTotal:N2}";
            lblEntertainmentTotal.Text = $"Entertainment: PHP {summary.EntertainmentTotal:N2}";
            lblGadgetsTotal.Text = $"Gadgets: PHP {summary.GadgetsTotal:N2}";
            lblOthersTotal.Text = $"Others: PHP {summary.OthersTotal:N2}";
        }

        private void RefreshGrid()
        {
            FilteredExpensesResult result = _service.GetFilteredExpenses(
                cboFilterCategory.SelectedItem?.ToString(),
                txtSearch.Text,
                chkDateRange.Checked,
                dtpFrom.Value.Date,
                dtpTo.Value.Date);

            dgvExpenses.Rows.Clear();

            foreach (ExpenseItem item in result.Items)
            {
                int rowIndex = dgvExpenses.Rows.Add(
                    item.Date.ToString("MM/dd/yyyy"),
                    item.Description,
                    item.Category,
                    item.Amount.ToString("N2"),
                    item.Payment,
                    item.Recurring ? "Yes" : "No");

                dgvExpenses.Rows[rowIndex].Tag = item;
            }

            lblDisplayedTotal.Text = $"Displayed: {result.DisplayedCount} | Total: PHP {result.DisplayedTotal:N2}";
            tslRecords.Text = $"Records: {result.TotalRecordCount}";
        }

        private void EditExpenseDialog(object? sender, EventArgs e)
        {
            ExpenseItem? selected = GetSelectedExpense();
            if (selected == null)
            {
                MessageBox.Show("Select an expense to edit.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new EditExpenseForm(_service, selected);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            MarkDirty();
            RefreshGrid();
            UpdateDashboard();
            tslStatus.Text = _service.IsDatabaseConnected
                ? "Expense updated (saved to MySQL)."
                : "Expense updated.";
        }

        private void DeleteExpenseWithConfirm(object? sender, EventArgs e)
        {
            ExpenseItem? selected = GetSelectedExpense();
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

            if (!_service.TryDeleteExpense(selected, out string error))
            {
                MessageBox.Show(error, "MySQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tslStatus.Text = "MySQL error (check XAMPP).";
                return;
            }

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

            if (_service.IsDatabaseConnected && _service.HasData)
            {
                DialogResult confirmClear = MessageBox.Show(
                    "Start fresh? This will also clear your current budget and expenses in MySQL.",
                    "Confirm Clear",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (confirmClear != DialogResult.Yes) return;
            }

            if (!_service.TryClearAll(out string error))
            {
                MessageBox.Show(error, "MySQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tslStatus.Text = "MySQL error (check XAMPP).";
                return;
            }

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

            if (!_service.TryImportFromJson(dialog.FileName, out int importedCount, out string error))
            {
                MessageBox.Show(
                    "Could not open the file.\n" + error,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            txtBudget.Clear();
            _currentFilePath = dialog.FileName;
            _isDirty = false;

            RefreshGrid();
            UpdateDashboard();
            UpdateTitle();
            tslStatus.Text = _service.IsDatabaseConnected
                ? $"Imported {importedCount} record(s) from {Path.GetFileName(dialog.FileName)} into MySQL."
                : $"Opened {importedCount} record(s) from {Path.GetFileName(dialog.FileName)}.";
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
            if (!_service.TryExportToJson(path, out int exportedCount, out string error))
            {
                MessageBox.Show(
                    "Could not save the file.\n" + error,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            _currentFilePath = path;
            _isDirty = false;
            UpdateTitle();
            tslStatus.Text = $"Saved {exportedCount} record(s) to {Path.GetFileName(path)}.";
            return true;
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

        private ExpenseItem? GetSelectedExpense()
        {
            DataGridViewRow? row = dgvExpenses.SelectedRows.Count > 0
                ? dgvExpenses.SelectedRows[0]
                : dgvExpenses.CurrentRow;

            return row?.Tag as ExpenseItem;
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
