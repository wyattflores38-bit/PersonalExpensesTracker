using PersonalExpensesBusinessLogic;
using PersonalExpensesDataLayer;

namespace ExpenseTrackerUI
{
    public partial class EditExpenseForm : Form
    {
        private readonly Expense _expense;

        public EditExpenseForm(Expense existing)
        {
            InitializeComponent();
            _expense = existing ?? throw new ArgumentNullException(nameof(existing));

            cboCategory.Items.AddRange(ExpenseTrackerService.Categories);
            cboPayment.Items.AddRange(ExpenseTrackerService.PaymentMethods);

            dtpDate.Value = existing.Date == default ? DateTime.Today : existing.Date;
            txtDescription.Text = existing.Description;

            if (!string.IsNullOrWhiteSpace(existing.Category))
            {
                if (!cboCategory.Items.Contains(existing.Category))
                {
                    cboCategory.Items.Add(existing.Category);
                }
                cboCategory.SelectedItem = existing.Category;
            }
            else if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }

            txtAmount.Text = existing.Amount.ToString("0.##");

            if (!string.IsNullOrWhiteSpace(existing.Payment))
            {
                if (!cboPayment.Items.Contains(existing.Payment))
                {
                    cboPayment.Items.Add(existing.Payment);
                }
                cboPayment.SelectedItem = existing.Payment;
            }
            else if (cboPayment.Items.Count > 0)
            {
                cboPayment.SelectedIndex = 0;
            }

            chkRecurring.Checked = existing.Recurring;
            txtNotes.Text = existing.Notes;
        }

        private bool ValidateInput()
        {
            errorProvider.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                errorProvider.SetError(txtDescription, "Description is required.");
                ok = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(cboCategory, "Please choose a category.");
                ok = false;
            }

            if (!double.TryParse(txtAmount.Text, out double amount) || double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
            {
                errorProvider.SetError(txtAmount, "Please enter a valid positive amount.");
                ok = false;
            }

            if (cboPayment.SelectedIndex < 0)
            {
                errorProvider.SetError(cboPayment, "Please choose a payment method.");
                ok = false;
            }

            return ok;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            _expense.Date = dtpDate.Value.Date;
            _expense.Description = txtDescription.Text.Trim();
            _expense.Category = cboCategory.Text;
            _expense.Amount = double.Parse(txtAmount.Text);
            _expense.Payment = cboPayment.Text;
            _expense.Recurring = chkRecurring.Checked;
            _expense.Notes = txtNotes.Text.Trim();

            DialogResult = DialogResult.OK;
        }
    }
}

