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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuNew = new ToolStripMenuItem();
            mnuOpen = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuExpense = new ToolStripMenuItem();
            mnuEdit = new ToolStripMenuItem();
            mnuDelete = new ToolStripMenuItem();
            mnuDatabase = new ToolStripMenuItem();
            mnuReconnectDb = new ToolStripMenuItem();
            mnuReloadDb = new ToolStripMenuItem();
            mnuDbInfo = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            mnuAbout = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tsbEdit = new ToolStripButton();
            tsbDelete = new ToolStripButton();
            groupBox1 = new GroupBox();
            lblRemaining = new Label();
            lblBudget = new Label();
            txtBudget = new TextBox();
            btnSetBudget = new Button();
            groupBox2 = new GroupBox();
            btnAddExpense = new Button();
            cmbPayment = new ComboBox();
            lblPayment = new Label();
            chkExpenseRecurring = new CheckBox();
            dtpExpenseDate = new DateTimePicker();
            lblExpenseDate = new Label();
            txtAmount = new TextBox();
            cmbCategory = new ComboBox();
            txtDescription = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            lblOthersTotal = new Label();
            lblGadgetsTotal = new Label();
            lblEntertainmentTotal = new Label();
            lblTransportTotal = new Label();
            lblBillsTotal = new Label();
            lblFoodTotal = new Label();
            label4 = new Label();
            lblFilterCategory = new Label();
            cboFilterCategory = new ComboBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            chkDateRange = new CheckBox();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            dgvExpenses = new DataGridView();
            lblDisplayedTotal = new Label();
            lblTotalSpent = new Label();
            btnDelete = new Button();
            statusStrip1 = new StatusStrip();
            tslStatus = new ToolStripStatusLabel();
            tslRecords = new ToolStripStatusLabel();
            tslClock = new ToolStripStatusLabel();
            tmrClock = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuExpense, mnuDatabase, mnuHelp });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuOpen, mnuSave, toolStripSeparator1, mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(46, 24);
            mnuFile.Text = "File";
            // 
            // mnuNew
            // 
            mnuNew.Name = "mnuNew";
            mnuNew.ShortcutKeys = Keys.Control | Keys.N;
            mnuNew.Size = new Size(181, 26);
            mnuNew.Text = "New";
            // 
            // mnuOpen
            // 
            mnuOpen.Name = "mnuOpen";
            mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpen.Size = new Size(181, 26);
            mnuOpen.Text = "Open";
            // 
            // mnuSave
            // 
            mnuSave.Name = "mnuSave";
            mnuSave.ShortcutKeys = Keys.Control | Keys.S;
            mnuSave.Size = new Size(181, 26);
            mnuSave.Text = "Save";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(178, 6);
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(181, 26);
            mnuExit.Text = "Exit";
            // 
            // mnuExpense
            // 
            mnuExpense.DropDownItems.AddRange(new ToolStripItem[] { mnuEdit, mnuDelete });
            mnuExpense.Name = "mnuExpense";
            mnuExpense.Size = new Size(77, 24);
            mnuExpense.Text = "Expense";
            // 
            // mnuEdit
            // 
            mnuEdit.Name = "mnuEdit";
            mnuEdit.Size = new Size(136, 26);
            mnuEdit.Text = "Edit";
            // 
            // mnuDelete
            // 
            mnuDelete.Name = "mnuDelete";
            mnuDelete.Size = new Size(136, 26);
            mnuDelete.Text = "Delete";
            // 
            // mnuDatabase
            // 
            mnuDatabase.DropDownItems.AddRange(new ToolStripItem[] { mnuReconnectDb, mnuReloadDb, mnuDbInfo });
            mnuDatabase.Name = "mnuDatabase";
            mnuDatabase.Size = new Size(85, 24);
            mnuDatabase.Text = "Database";
            // 
            // mnuReconnectDb
            // 
            mnuReconnectDb.Name = "mnuReconnectDb";
            mnuReconnectDb.Size = new Size(216, 26);
            mnuReconnectDb.Text = "Reconnect MySQL";
            // 
            // mnuReloadDb
            // 
            mnuReloadDb.Name = "mnuReloadDb";
            mnuReloadDb.Size = new Size(216, 26);
            mnuReloadDb.Text = "Reload from MySQL";
            // 
            // mnuDbInfo
            // 
            mnuDbInfo.Name = "mnuDbInfo";
            mnuDbInfo.Size = new Size(216, 26);
            mnuDbInfo.Text = "Connection Info";
            // 
            // mnuHelp
            // 
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuAbout });
            mnuHelp.Name = "mnuHelp";
            mnuHelp.Size = new Size(55, 24);
            mnuHelp.Text = "Help";
            // 
            // mnuAbout
            // 
            mnuAbout.Name = "mnuAbout";
            mnuAbout.Size = new Size(133, 26);
            mnuAbout.Text = "About";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbEdit, tsbDelete });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(900, 27);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbEdit
            // 
            tsbEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbEdit.Name = "tsbEdit";
            tsbEdit.Size = new Size(39, 24);
            tsbEdit.Text = "Edit";
            // 
            // tsbDelete
            // 
            tsbDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbDelete.Name = "tsbDelete";
            tsbDelete.Size = new Size(57, 24);
            tsbDelete.Text = "Delete";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblRemaining);
            groupBox1.Controls.Add(lblBudget);
            groupBox1.Controls.Add(txtBudget);
            groupBox1.Controls.Add(btnSetBudget);
            groupBox1.Location = new Point(12, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(876, 66);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Budget Setup";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemaining.Location = new Point(630, 24);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(189, 25);
            lblRemaining.TabIndex = 3;
            lblRemaining.Text = "Remaining: PHP 0.00";
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBudget.Location = new Point(400, 25);
            lblBudget.Name = "lblBudget";
            lblBudget.Size = new Size(143, 23);
            lblBudget.TabIndex = 2;
            lblBudget.Text = "Budget: PHP 0.00";
            // 
            // txtBudget
            // 
            txtBudget.Location = new Point(124, 24);
            txtBudget.Name = "txtBudget";
            txtBudget.Size = new Size(207, 27);
            txtBudget.TabIndex = 1;
            // 
            // btnSetBudget
            // 
            btnSetBudget.Location = new Point(6, 23);
            btnSetBudget.Name = "btnSetBudget";
            btnSetBudget.Size = new Size(112, 29);
            btnSetBudget.TabIndex = 0;
            btnSetBudget.Text = "Add Budget";
            btnSetBudget.UseVisualStyleBackColor = true;
            btnSetBudget.Click += btnSetBudget_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnAddExpense);
            groupBox2.Controls.Add(cmbPayment);
            groupBox2.Controls.Add(lblPayment);
            groupBox2.Controls.Add(chkExpenseRecurring);
            groupBox2.Controls.Add(dtpExpenseDate);
            groupBox2.Controls.Add(lblExpenseDate);
            groupBox2.Controls.Add(txtAmount);
            groupBox2.Controls.Add(cmbCategory);
            groupBox2.Controls.Add(txtDescription);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 134);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(430, 246);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "ADD NEW EXPENSE";
            // 
            // btnAddExpense
            // 
            btnAddExpense.Location = new Point(111, 202);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(180, 30);
            btnAddExpense.TabIndex = 11;
            btnAddExpense.Text = "+ Add Expense";
            btnAddExpense.UseVisualStyleBackColor = true;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // cmbPayment
            // 
            cmbPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayment.FormattingEnabled = true;
            cmbPayment.Items.AddRange(new object[] { "Cash", "Credit Card", "GCash" });
            cmbPayment.Location = new Point(111, 162);
            cmbPayment.Name = "cmbPayment";
            cmbPayment.Size = new Size(288, 28);
            cmbPayment.TabIndex = 10;
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Location = new Point(17, 165);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(68, 20);
            lblPayment.TabIndex = 9;
            lblPayment.Text = "Payment:";
            // 
            // chkExpenseRecurring
            // 
            chkExpenseRecurring.AutoSize = true;
            chkExpenseRecurring.Location = new Point(282, 130);
            chkExpenseRecurring.Name = "chkExpenseRecurring";
            chkExpenseRecurring.Size = new Size(94, 24);
            chkExpenseRecurring.TabIndex = 8;
            chkExpenseRecurring.Text = "Recurring";
            chkExpenseRecurring.UseVisualStyleBackColor = true;
            // 
            // dtpExpenseDate
            // 
            dtpExpenseDate.Format = DateTimePickerFormat.Short;
            dtpExpenseDate.Location = new Point(111, 128);
            dtpExpenseDate.Name = "dtpExpenseDate";
            dtpExpenseDate.Size = new Size(156, 27);
            dtpExpenseDate.TabIndex = 7;
            // 
            // lblExpenseDate
            // 
            lblExpenseDate.AutoSize = true;
            lblExpenseDate.Location = new Point(17, 131);
            lblExpenseDate.Name = "lblExpenseDate";
            lblExpenseDate.Size = new Size(44, 20);
            lblExpenseDate.TabIndex = 6;
            lblExpenseDate.Text = "Date:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(111, 94);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(288, 27);
            txtAmount.TabIndex = 5;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Food & Drinks", "Bills & Utilities", "Transportation", "Entertainment", "Gadgets", "Others" });
            cmbCategory.Location = new Point(111, 60);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(288, 28);
            cmbCategory.TabIndex = 4;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(111, 26);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(288, 27);
            txtDescription.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 97);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 2;
            label3.Text = "Amount:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 63);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 1;
            label2.Text = "Category:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 29);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 0;
            label1.Text = "Description:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblOthersTotal);
            groupBox3.Controls.Add(lblGadgetsTotal);
            groupBox3.Controls.Add(lblEntertainmentTotal);
            groupBox3.Controls.Add(lblTransportTotal);
            groupBox3.Controls.Add(lblBillsTotal);
            groupBox3.Controls.Add(lblFoodTotal);
            groupBox3.Location = new Point(456, 134);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(432, 246);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "SPENDING BY CATEGORY";
            // 
            // lblOthersTotal
            // 
            lblOthersTotal.AutoSize = true;
            lblOthersTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOthersTotal.Location = new Point(25, 200);
            lblOthersTotal.Name = "lblOthersTotal";
            lblOthersTotal.Size = new Size(138, 23);
            lblOthersTotal.TabIndex = 5;
            lblOthersTotal.Text = "Others: PHP 0.00";
            // 
            // lblGadgetsTotal
            // 
            lblGadgetsTotal.AutoSize = true;
            lblGadgetsTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGadgetsTotal.Location = new Point(25, 166);
            lblGadgetsTotal.Name = "lblGadgetsTotal";
            lblGadgetsTotal.Size = new Size(148, 23);
            lblGadgetsTotal.TabIndex = 4;
            lblGadgetsTotal.Text = "Gadgets: PHP 0.00";
            // 
            // lblEntertainmentTotal
            // 
            lblEntertainmentTotal.AutoSize = true;
            lblEntertainmentTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEntertainmentTotal.Location = new Point(25, 132);
            lblEntertainmentTotal.Name = "lblEntertainmentTotal";
            lblEntertainmentTotal.Size = new Size(196, 23);
            lblEntertainmentTotal.TabIndex = 3;
            lblEntertainmentTotal.Text = "Entertainment: PHP 0.00";
            // 
            // lblTransportTotal
            // 
            lblTransportTotal.AutoSize = true;
            lblTransportTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTransportTotal.Location = new Point(25, 98);
            lblTransportTotal.Name = "lblTransportTotal";
            lblTransportTotal.Size = new Size(198, 23);
            lblTransportTotal.TabIndex = 2;
            lblTransportTotal.Text = "Transportation: PHP 0.00";
            // 
            // lblBillsTotal
            // 
            lblBillsTotal.AutoSize = true;
            lblBillsTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBillsTotal.Location = new Point(25, 64);
            lblBillsTotal.Name = "lblBillsTotal";
            lblBillsTotal.Size = new Size(211, 23);
            lblBillsTotal.TabIndex = 1;
            lblBillsTotal.Text = "Bills and Utilities: PHP 0.00";
            // 
            // lblFoodTotal
            // 
            lblFoodTotal.AutoSize = true;
            lblFoodTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFoodTotal.Location = new Point(25, 30);
            lblFoodTotal.Name = "lblFoodTotal";
            lblFoodTotal.Size = new Size(211, 23);
            lblFoodTotal.TabIndex = 0;
            lblFoodTotal.Text = "Food and Drinks: PHP 0.00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(14, 392);
            label4.Name = "label4";
            label4.Size = new Size(143, 21);
            label4.TabIndex = 5;
            label4.Text = "EXPENSE HISTORY";
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Location = new Point(165, 392);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(72, 20);
            lblFilterCategory.TabIndex = 6;
            lblFilterCategory.Text = "Category:";
            // 
            // cboFilterCategory
            // 
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.FormattingEnabled = true;
            cboFilterCategory.Location = new Point(240, 388);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(176, 28);
            cboFilterCategory.TabIndex = 7;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(434, 392);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(56, 20);
            lblSearch.TabIndex = 8;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(494, 389);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search description...";
            txtSearch.Size = new Size(394, 27);
            txtSearch.TabIndex = 9;
            // 
            // chkDateRange
            // 
            chkDateRange.AutoSize = true;
            chkDateRange.Location = new Point(165, 424);
            chkDateRange.Name = "chkDateRange";
            chkDateRange.Size = new Size(108, 24);
            chkDateRange.TabIndex = 10;
            chkDateRange.Text = "Date range:";
            chkDateRange.UseVisualStyleBackColor = true;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(276, 422);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(140, 27);
            dtpFrom.TabIndex = 11;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(426, 426);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(23, 20);
            lblTo.TabIndex = 12;
            lblTo.Text = "to";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(454, 422);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(140, 27);
            dtpTo.TabIndex = 13;
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenses.Location = new Point(12, 458);
            dgvExpenses.MultiSelect = false;
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersWidth = 51;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(876, 168);
            dgvExpenses.TabIndex = 14;
            // 
            // lblDisplayedTotal
            // 
            lblDisplayedTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDisplayedTotal.AutoSize = true;
            lblDisplayedTotal.Location = new Point(14, 634);
            lblDisplayedTotal.Name = "lblDisplayedTotal";
            lblDisplayedTotal.Size = new Size(200, 20);
            lblDisplayedTotal.TabIndex = 15;
            lblDisplayedTotal.Text = "Displayed: 0 | Total: PHP 0.00";
            // 
            // lblTotalSpent
            // 
            lblTotalSpent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalSpent.AutoSize = true;
            lblTotalSpent.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalSpent.Location = new Point(14, 656);
            lblTotalSpent.Name = "lblTotalSpent";
            lblTotalSpent.Size = new Size(181, 25);
            lblTotalSpent.TabIndex = 16;
            lblTotalSpent.Text = "Total Spent: PHP 0.00";
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Location = new Point(696, 644);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(192, 30);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "Delete Selected Row";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { tslStatus, tslRecords, tslClock });
            statusStrip1.Location = new Point(0, 684);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 26);
            statusStrip1.TabIndex = 18;
            statusStrip1.Text = "statusStrip1";
            // 
            // tslStatus
            // 
            tslStatus.Name = "tslStatus";
            tslStatus.Size = new Size(50, 20);
            tslStatus.Text = "Ready";
            // 
            // tslRecords
            // 
            tslRecords.Name = "tslRecords";
            tslRecords.Size = new Size(100, 20);
            tslRecords.Spring = true;
            tslRecords.Text = "Records: 0";
            // 
            // tslClock
            // 
            tslClock.Name = "tslClock";
            tslClock.Size = new Size(183, 20);
            tslClock.Text = "Dec 17, 2026  03:10:00 AM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 710);
            Controls.Add(statusStrip1);
            Controls.Add(btnDelete);
            Controls.Add(lblTotalSpent);
            Controls.Add(lblDisplayedTotal);
            Controls.Add(dgvExpenses);
            Controls.Add(dtpTo);
            Controls.Add(lblTo);
            Controls.Add(dtpFrom);
            Controls.Add(chkDateRange);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(cboFilterCategory);
            Controls.Add(lblFilterCategory);
            Controls.Add(label4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Expense Tracker";
            FormClosing += Form1_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuNew;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuSave;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuExpense;
        private ToolStripMenuItem mnuEdit;
        private ToolStripMenuItem mnuDelete;
        private ToolStripMenuItem mnuDatabase;
        private ToolStripMenuItem mnuReconnectDb;
        private ToolStripMenuItem mnuReloadDb;
        private ToolStripMenuItem mnuDbInfo;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuAbout;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbEdit;
        private ToolStripButton tsbDelete;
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
        private Label lblExpenseDate;
        private DateTimePicker dtpExpenseDate;
        private CheckBox chkExpenseRecurring;
        private Label lblPayment;
        private ComboBox cmbPayment;
        private Button btnAddExpense;
        private TextBox txtAmount;
        private Label lblTransportTotal;
        private Label lblBillsTotal;
        private Label lblFoodTotal;
        private Label lblEntertainmentTotal;
        private Label lblGadgetsTotal;
        private Label label4;
        private Label lblFilterCategory;
        private ComboBox cboFilterCategory;
        private Label lblSearch;
        private TextBox txtSearch;
        private CheckBox chkDateRange;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private DataGridView dgvExpenses;
        private Label lblDisplayedTotal;
        private Label lblTotalSpent;
        private Button btnDelete;
        private Label lblOthersTotal;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tslStatus;
        private ToolStripStatusLabel tslRecords;
        private ToolStripStatusLabel tslClock;
        private System.Windows.Forms.Timer tmrClock;
    }
}
