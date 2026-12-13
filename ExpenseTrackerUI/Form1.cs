namespace ExpenseTrackerUI
{
    public partial class Form1 : Form
    {
        private double totalBudget = 0;
        public Form1()
        {
            InitializeComponent();
            SetupGrid();
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private void SetupGrid()
        {
            dgvExpenses.Columns.Add("Description", "Description");
            dgvExpenses.Columns.Add("Category", "Category");
            dgvExpenses.Columns.Add("Amount", "Amount (PHP)");
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnSetBudget_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtBudget.Text, out double budget) && budget > 0)
            {
                totalBudget = budget;
                UpdateDashboard();
            }
            else
            {
                MessageBox.Show("Please enter a valid positive budget.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddExpense_Click(object sender, EventArgs e )
        {
            string desc = txtDescription.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString() ?? "Others";

            if (string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("Please enter an expense description.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtAmount.Text, out double amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid positive amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvExpenses.Rows.Add(desc, category, amount.ToString("N2"));

            txtDescription.Clear();
            txtAmount.Clear();
            txtDescription.Focus();

            UpdateDashboard();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count > 0)
            {
                dgvExpenses.Rows.RemoveAt(dgvExpenses.SelectedRows[0].Index);
                UpdateDashboard();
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
            double othersTotal = 0;

            foreach (DataGridViewRow row in dgvExpenses.Rows)
            {
                string cat = row.Cells["Category"].Value?.ToString() ?? "Others";
                if (double.TryParse(row.Cells["Amount"].Value?.ToString(), out double amt))
                {
                    totalSpent += amt;

                    switch (cat)
                    {
                        case "Food and Drinks":
                            foodTotal += amt;
                            break;
                        case "Bills and Utilities":
                            billsTotal += amt;
                            break;
                        case "Transportation":
                            transportTotal += amt;
                            break;
                        case "Entertainment":
                            entertainmentTotal += amt;
                            break;  
                        default:
                            othersTotal += amt;
                            break;
                    }
                }
            }

            double remaining = totalBudget - totalSpent;

            lblBudget.Text = $"Budget: PHP {totalBudget:N2}";
            lblTotalSpent.Text = $"Total Spent: PHP {totalSpent:N2}";
            lblRemaining.Text = $"Remaining: PHP {remaining:N2}";
            lblRemaining.ForeColor = remaining < 0 ? Color.Red : Color.DarkGreen;

            lblFoodTotal.Text = $"Food and Drinks: PHP {foodTotal:N2}";
            lblBillsTotal.Text = $"Bills and Utilities: PHP {billsTotal:N2}";
            lblTransportTotal.Text = $"Transportation: PHP {transportTotal:N2}";
            lblEntertainmentTotal.Text = $"Entertainment: PHP {entertainmentTotal:N2}";
            lblOthersTotal.Text = $"Others: PHP {othersTotal:N2}";
        }
    }
}
