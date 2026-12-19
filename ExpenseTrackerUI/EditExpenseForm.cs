using PersonalExpensesBusinessLogic;

namespace ExpenseTrackerUI
{
    public partial class EditExpenseForm : Form
    {
        private readonly ExpenseTrackerService _service;
        private readonly ExpenseItem _expense;

        public EditExpenseForm(ExpenseTrackerService service, ExpenseItem existing)
        {
            InitializeComponent();
            _service = service ?? throw new ArgumentNullException(nameof(service));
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            bool updated = _service.TryUpdateExpense(
                _expense,
                dtpDate.Value.Date,
                txtDescription.Text,
                cboCategory.SelectedIndex >= 0 ? cboCategory.Text : null,
                txtAmount.Text,
                cboPayment.SelectedIndex >= 0 ? cboPayment.Text : null,
                chkRecurring.Checked,
                txtNotes.Text,
                out string errorTitle,
                out string errorMessage,
                out string errorField);

            if (!updated)
            {
                switch (errorField)
                {
                    case "Description":
                        errorProvider.SetError(txtDescription, errorMessage);
                        txtDescription.Focus();
                        break;
                    case "Category":
                        errorProvider.SetError(cboCategory, errorMessage);
                        cboCategory.Focus();
                        break;
                    case "Amount":
                        errorProvider.SetError(txtAmount, errorMessage);
                        txtAmount.Focus();
                        break;
                    case "Payment":
                        errorProvider.SetError(cboPayment, errorMessage);
                        cboPayment.Focus();
                        break;
                }

                if (errorTitle == "Insufficient Budget" || errorTitle == "MySQL Error")
                {
                    MessageBoxIcon icon = errorTitle == "MySQL Error" ? MessageBoxIcon.Error : MessageBoxIcon.Warning;
                    MessageBox.Show(errorMessage, errorTitle, MessageBoxButtons.OK, icon);
                }

                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
