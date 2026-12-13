namespace ExpenseTrackerUI
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            lblRemaining = new Label();
            lblBudget = new Label();
            txtBudget = new TextBox();
            btnSetBudget = new Button();
            groupBox2 = new GroupBox();
            btnAddExpense = new Button();
            txtAmount = new TextBox();
            cmbCategory = new ComboBox();
            txtDescription = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            lblOthersTotal = new Label();
            lblEntertainmentTotal = new Label();
            lblTransportTotal = new Label();
            lblBillsTotal = new Label();
            lblFoodTotal = new Label();
            label4 = new Label();
            dgvExpenses = new DataGridView();
            lblTotalSpent = new Label();
            btnDelete = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblRemaining);
            groupBox1.Controls.Add(lblBudget);
            groupBox1.Controls.Add(txtBudget);
            groupBox1.Controls.Add(btnSetBudget);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(846, 73);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Budget Setup";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemaining.Location = new Point(621, 28);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(189, 25);
            lblRemaining.TabIndex = 3;
            lblRemaining.Text = "Remaining: PHP 0.00";
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBudget.Location = new Point(400, 29);
            lblBudget.Name = "lblBudget";
            lblBudget.Size = new Size(143, 23);
            lblBudget.TabIndex = 2;
            lblBudget.Text = "Budget: PHP 0.00";
            // 
            // txtBudget
            // 
            txtBudget.Location = new Point(124, 28);
            txtBudget.Name = "txtBudget";
            txtBudget.Size = new Size(207, 27);
            txtBudget.TabIndex = 1;
            // 
            // btnSetBudget
            // 
            btnSetBudget.Location = new Point(6, 27);
            btnSetBudget.Name = "btnSetBudget";
            btnSetBudget.Size = new Size(112, 29);
            btnSetBudget.TabIndex = 0;
            btnSetBudget.Text = "Set Budget";
            btnSetBudget.UseVisualStyleBackColor = true;
            btnSetBudget.Click += btnSetBudget_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnAddExpense);
            groupBox2.Controls.Add(txtAmount);
            groupBox2.Controls.Add(cmbCategory);
            groupBox2.Controls.Add(txtDescription);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 99);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(415, 225);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "ADD NEW EXPENSE";
            // 
            // btnAddExpense
            // 
            btnAddExpense.Location = new Point(111, 176);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(166, 29);
            btnAddExpense.TabIndex = 6;
            btnAddExpense.Text = "+ Add Expense";
            btnAddExpense.UseVisualStyleBackColor = true;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(111, 127);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(260, 27);
            txtAmount.TabIndex = 5;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Food & Drinks", "Bills & Utilities", "Transportation", "Entertainment", "Others" });
            cmbCategory.Location = new Point(111, 82);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(260, 28);
            cmbCategory.TabIndex = 4;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(111, 40);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(260, 27);
            txtDescription.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 127);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 2;
            label3.Text = "Amount:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 85);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 1;
            label2.Text = "Category:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 40);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 0;
            label1.Text = "Description:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblOthersTotal);
            groupBox3.Controls.Add(lblEntertainmentTotal);
            groupBox3.Controls.Add(lblTransportTotal);
            groupBox3.Controls.Add(lblBillsTotal);
            groupBox3.Controls.Add(lblFoodTotal);
            groupBox3.Location = new Point(443, 99);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(415, 225);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "SPENDING BY CATEGORY";
            // 
            // lblOthersTotal
            // 
            lblOthersTotal.AutoSize = true;
            lblOthersTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOthersTotal.Location = new Point(25, 176);
            lblOthersTotal.Name = "lblOthersTotal";
            lblOthersTotal.Size = new Size(138, 23);
            lblOthersTotal.TabIndex = 4;
            lblOthersTotal.Text = "Others: PHP 0.00";
            // 
            // lblEntertainmentTotal
            // 
            lblEntertainmentTotal.AutoSize = true;
            lblEntertainmentTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEntertainmentTotal.Location = new Point(25, 145);
            lblEntertainmentTotal.Name = "lblEntertainmentTotal";
            lblEntertainmentTotal.Size = new Size(196, 23);
            lblEntertainmentTotal.TabIndex = 3;
            lblEntertainmentTotal.Text = "Entertainment: PHP 0.00";
            // 
            // lblTransportTotal
            // 
            lblTransportTotal.AutoSize = true;
            lblTransportTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTransportTotal.Location = new Point(25, 111);
            lblTransportTotal.Name = "lblTransportTotal";
            lblTransportTotal.Size = new Size(198, 23);
            lblTransportTotal.TabIndex = 2;
            lblTransportTotal.Text = "Transportation: PHP 0.00";
            // 
            // lblBillsTotal
            // 
            lblBillsTotal.AutoSize = true;
            lblBillsTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBillsTotal.Location = new Point(25, 73);
            lblBillsTotal.Name = "lblBillsTotal";
            lblBillsTotal.Size = new Size(211, 23);
            lblBillsTotal.TabIndex = 1;
            lblBillsTotal.Text = "Bills and Utilities: PHP 0.00";
            // 
            // lblFoodTotal
            // 
            lblFoodTotal.AutoSize = true;
            lblFoodTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFoodTotal.Location = new Point(25, 37);
            lblFoodTotal.Name = "lblFoodTotal";
            lblFoodTotal.Size = new Size(211, 23);
            lblFoodTotal.TabIndex = 0;
            lblFoodTotal.Text = "Food and Drinks: PHP 0.00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 338);
            label4.Name = "label4";
            label4.Size = new Size(131, 20);
            label4.TabIndex = 6;
            label4.Text = "EXPENSE HISTORY";
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenses.Location = new Point(17, 366);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.RowHeadersWidth = 51;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(839, 142);
            dgvExpenses.TabIndex = 7;
            // 
            // lblTotalSpent
            // 
            lblTotalSpent.AutoSize = true;
            lblTotalSpent.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalSpent.Location = new Point(18, 525);
            lblTotalSpent.Name = "lblTotalSpent";
            lblTotalSpent.Size = new Size(181, 25);
            lblTotalSpent.TabIndex = 8;
            lblTotalSpent.Text = "Total Spent: PHP 0.00";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(664, 525);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(192, 29);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete Selected Row";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 568);
            Controls.Add(btnDelete);
            Controls.Add(lblTotalSpent);
            Controls.Add(dgvExpenses);
            Controls.Add(label4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Personal Expense Tracker";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblBudget;
        private TextBox txtBudget;
        private Button btnSetBudget;
        private Label lblRemaining;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private ComboBox cmbCategory;
        private TextBox txtDescription;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnAddExpense;
        private TextBox txtAmount;
        private Label lblTransportTotal;
        private Label lblBillsTotal;
        private Label lblFoodTotal;
        private Label lblEntertainmentTotal;
        private Label label4;
        private DataGridView dgvExpenses;
        private Label lblTotalSpent;
        private Button btnDelete;
        private Label lblOthersTotal;
    }
}
