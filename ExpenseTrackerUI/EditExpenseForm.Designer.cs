namespace ExpenseTrackerUI
{
    partial class EditExpenseForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblPayment = new Label();
            cboPayment = new ComboBox();
            chkRecurring = new CheckBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(24, 24);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(44, 20);
            lblDate.TabIndex = 0;
            lblDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(132, 20);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(160, 27);
            dtpDate.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(24, 64);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(88, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(132, 61);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(310, 27);
            txtDescription.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(24, 104);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(72, 20);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Category:";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(132, 101);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(220, 28);
            cboCategory.TabIndex = 5;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(24, 144);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(102, 20);
            lblAmount.TabIndex = 6;
            lblAmount.Text = "Amount (PHP):";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(132, 141);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(220, 27);
            txtAmount.TabIndex = 7;
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Location = new Point(24, 184);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(70, 20);
            lblPayment.TabIndex = 8;
            lblPayment.Text = "Payment:";
            // 
            // cboPayment
            // 
            cboPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayment.FormattingEnabled = true;
            cboPayment.Location = new Point(132, 181);
            cboPayment.Name = "cboPayment";
            cboPayment.Size = new Size(220, 28);
            cboPayment.TabIndex = 9;
            // 
            // chkRecurring
            // 
            chkRecurring.AutoSize = true;
            chkRecurring.Location = new Point(132, 222);
            chkRecurring.Name = "chkRecurring";
            chkRecurring.Size = new Size(148, 24);
            chkRecurring.TabIndex = 10;
            chkRecurring.Text = "Recurring expense";
            chkRecurring.UseVisualStyleBackColor = true;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(24, 260);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(51, 20);
            lblNotes.TabIndex = 11;
            lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(132, 257);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(310, 96);
            txtNotes.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(220, 372);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 30);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Changes";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(348, 372);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 30);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // EditExpenseForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(472, 420);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(chkRecurring);
            Controls.Add(cboPayment);
            Controls.Add(lblPayment);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditExpenseForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Expense";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblPayment;
        private ComboBox cboPayment;
        private CheckBox chkRecurring;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}

