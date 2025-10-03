namespace PersonnelManagementSystem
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
            dgvEmployees = new DataGridView();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtDepartment = new TextBox();
            numSalary = new NumericUpDown();
            dtpHireDate = new DateTimePicker();
            btnAddEmployee = new Button();
            btnEditEmployee = new Button();
            btnDeleteEmployee = new Button();
            lblTotalSalaries = new Label();
            dgvExpenses = new DataGridView();
            cmbEmployeeForExpense = new ComboBox();
            txtExpenseAmount = new TextBox();
            txtExpenseCategory = new TextBox();
            txtExpenseDescription = new TextBox();
            dtpExpenseDate = new DateTimePicker();
            btnAddExpense = new Button();
            lblTotalExpenses = new Label();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnFilter = new Button();
            btnExportCsv = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            btnDeleteExpense = new Button();
            label13 = new Label();
            toolTip1 = new ToolTip(components);
            label14 = new Label();
            label15 = new Label();
            label17 = new Label();
            label16 = new Label();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // dgvEmployees
            // 
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Location = new Point(54, 273);
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.Size = new Size(427, 182);
            dgvEmployees.TabIndex = 0;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(126, 47);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(100, 23);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(126, 76);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 23);
            txtLastName.TabIndex = 2;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(126, 105);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(100, 23);
            txtDepartment.TabIndex = 3;
            // 
            // numSalary
            // 
            numSalary.Location = new Point(126, 137);
            numSalary.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numSalary.Name = "numSalary";
            numSalary.Size = new Size(120, 23);
            numSalary.TabIndex = 4;
            // 
            // dtpHireDate
            // 
            dtpHireDate.Location = new Point(126, 166);
            dtpHireDate.Name = "dtpHireDate";
            dtpHireDate.Size = new Size(200, 23);
            dtpHireDate.TabIndex = 5;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.Location = new Point(70, 213);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Size = new Size(77, 23);
            btnAddEmployee.TabIndex = 6;
            btnAddEmployee.Text = "Ekle";
            btnAddEmployee.UseVisualStyleBackColor = true;
            btnAddEmployee.Click += btnAddEmployee_Click;
            // 
            // btnEditEmployee
            // 
            btnEditEmployee.Location = new Point(153, 213);
            btnEditEmployee.Name = "btnEditEmployee";
            btnEditEmployee.Size = new Size(77, 23);
            btnEditEmployee.TabIndex = 7;
            btnEditEmployee.Text = "Güncelle";
            btnEditEmployee.UseVisualStyleBackColor = true;
            btnEditEmployee.Click += btnEditEmployee_Click;
            // 
            // btnDeleteEmployee
            // 
            btnDeleteEmployee.Location = new Point(236, 213);
            btnDeleteEmployee.Name = "btnDeleteEmployee";
            btnDeleteEmployee.Size = new Size(77, 23);
            btnDeleteEmployee.TabIndex = 8;
            btnDeleteEmployee.Text = "Sil";
            btnDeleteEmployee.UseVisualStyleBackColor = true;
            btnDeleteEmployee.Click += btnDeleteEmployee_Click;
            // 
            // lblTotalSalaries
            // 
            lblTotalSalaries.AutoSize = true;
            lblTotalSalaries.ForeColor = Color.Black;
            lblTotalSalaries.Location = new Point(206, 467);
            lblTotalSalaries.Name = "lblTotalSalaries";
            lblTotalSalaries.Size = new Size(81, 15);
            lblTotalSalaries.TabIndex = 9;
            lblTotalSalaries.Text = "Toplam maaş:";
            // 
            // dgvExpenses
            // 
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenses.Location = new Point(549, 273);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.Size = new Size(397, 182);
            dgvExpenses.TabIndex = 10;
            // 
            // cmbEmployeeForExpense
            // 
            cmbEmployeeForExpense.FormattingEnabled = true;
            cmbEmployeeForExpense.Location = new Point(632, 53);
            cmbEmployeeForExpense.Name = "cmbEmployeeForExpense";
            cmbEmployeeForExpense.Size = new Size(121, 23);
            cmbEmployeeForExpense.TabIndex = 11;
            // 
            // txtExpenseAmount
            // 
            txtExpenseAmount.Location = new Point(632, 92);
            txtExpenseAmount.Name = "txtExpenseAmount";
            txtExpenseAmount.Size = new Size(100, 23);
            txtExpenseAmount.TabIndex = 12;
            // 
            // txtExpenseCategory
            // 
            txtExpenseCategory.Location = new Point(632, 128);
            txtExpenseCategory.Name = "txtExpenseCategory";
            txtExpenseCategory.Size = new Size(100, 23);
            txtExpenseCategory.TabIndex = 13;
            // 
            // txtExpenseDescription
            // 
            txtExpenseDescription.Location = new Point(632, 163);
            txtExpenseDescription.Name = "txtExpenseDescription";
            txtExpenseDescription.Size = new Size(100, 23);
            txtExpenseDescription.TabIndex = 14;
            // 
            // dtpExpenseDate
            // 
            dtpExpenseDate.Location = new Point(632, 198);
            dtpExpenseDate.Name = "dtpExpenseDate";
            dtpExpenseDate.Size = new Size(200, 23);
            dtpExpenseDate.TabIndex = 15;
            // 
            // btnAddExpense
            // 
            btnAddExpense.Location = new Point(657, 227);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(75, 23);
            btnAddExpense.TabIndex = 16;
            btnAddExpense.Text = "Gider Ekle";
            btnAddExpense.UseVisualStyleBackColor = true;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // lblTotalExpenses
            // 
            lblTotalExpenses.AutoSize = true;
            lblTotalExpenses.ForeColor = Color.Black;
            lblTotalExpenses.Location = new Point(696, 467);
            lblTotalExpenses.Name = "lblTotalExpenses";
            lblTotalExpenses.Size = new Size(101, 15);
            lblTotalExpenses.TabIndex = 17;
            lblTotalExpenses.Text = "Toplam Harcama:";
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(305, 513);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(200, 23);
            dtpFrom.TabIndex = 18;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(549, 513);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(200, 23);
            dtpTo.TabIndex = 19;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(430, 577);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 23);
            btnFilter.TabIndex = 20;
            btnFilter.Text = "Filtrele";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(549, 577);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(125, 23);
            btnExportCsv.TabIndex = 21;
            btnExportCsv.Text = "Excel Çıktısı Al";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(76, 53);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 22;
            label1.Text = "İsim:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(57, 79);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 23;
            label2.Text = "Soyisim:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(42, 108);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 24;
            label3.Text = "Departman:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(70, 139);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 25;
            label4.Text = "Maaş:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(26, 172);
            label5.Name = "label5";
            label5.Size = new Size(82, 15);
            label5.TabIndex = 26;
            label5.Text = "İşe Giriş Tarihi:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Black;
            label6.Location = new Point(565, 56);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 27;
            label6.Text = "Çalışanlar:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Black;
            label7.Location = new Point(548, 95);
            label7.Name = "label7";
            label7.Size = new Size(78, 15);
            label7.TabIndex = 28;
            label7.Text = "Gider Miktarı:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Black;
            label8.Location = new Point(533, 131);
            label8.Name = "label8";
            label8.Size = new Size(93, 15);
            label8.TabIndex = 29;
            label8.Text = "Gider Kategorisi:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Black;
            label9.Location = new Point(567, 166);
            label9.Name = "label9";
            label9.Size = new Size(59, 15);
            label9.TabIndex = 30;
            label9.Text = "Açıklama:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.Black;
            label10.Location = new Point(590, 204);
            label10.Name = "label10";
            label10.Size = new Size(36, 15);
            label10.TabIndex = 31;
            label10.Text = "Tarih:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.Black;
            label11.Location = new Point(351, 495);
            label11.Name = "label11";
            label11.Size = new Size(89, 15);
            label11.TabIndex = 32;
            label11.Text = "Başlangıç Tarihi";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.ForeColor = Color.Black;
            label12.Location = new Point(613, 495);
            label12.Name = "label12";
            label12.Size = new Size(61, 15);
            label12.TabIndex = 33;
            label12.Text = "Bitiş Tarihi";
            // 
            // btnDeleteExpense
            // 
            btnDeleteExpense.Location = new Point(776, 227);
            btnDeleteExpense.Name = "btnDeleteExpense";
            btnDeleteExpense.Size = new Size(128, 23);
            btnDeleteExpense.TabIndex = 34;
            btnDeleteExpense.Text = "Seçili Harcamayı Sil";
            btnDeleteExpense.UseVisualStyleBackColor = true;
            btnDeleteExpense.Click += btnDeleteExpense_Click;
            // 
            // label13
            // 
            label13.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label13.AutoSize = true;
            label13.ForeColor = Color.Red;
            label13.Location = new Point(759, 56);
            label13.Name = "label13";
            label13.Size = new Size(12, 15);
            label13.TabIndex = 35;
            label13.Text = "*";
            toolTip1.SetToolTip(label13, "Doldurulması Zorunlu Alan");
            // 
            // label14
            // 
            label14.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label14.AutoSize = true;
            label14.ForeColor = Color.Red;
            label14.Location = new Point(737, 131);
            label14.Name = "label14";
            label14.Size = new Size(12, 15);
            label14.TabIndex = 36;
            label14.Text = "*";
            toolTip1.SetToolTip(label14, "Doldurulması Zorunlu Alan");
            // 
            // label15
            // 
            label15.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label15.AutoSize = true;
            label15.ForeColor = Color.Red;
            label15.Location = new Point(737, 95);
            label15.Name = "label15";
            label15.Size = new Size(12, 15);
            label15.TabIndex = 37;
            label15.Text = "*";
            toolTip1.SetToolTip(label15, "Doldurulması Zorunlu Alan");
            // 
            // label17
            // 
            label17.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label17.AutoSize = true;
            label17.ForeColor = Color.Red;
            label17.Location = new Point(838, 204);
            label17.Name = "label17";
            label17.Size = new Size(12, 15);
            label17.TabIndex = 39;
            label17.Text = "*";
            toolTip1.SetToolTip(label17, "Doldurulması Zorunlu Alan");
            // 
            // label16
            // 
            label16.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label16.AutoSize = true;
            label16.ForeColor = Color.Red;
            label16.Location = new Point(252, 139);
            label16.Name = "label16";
            label16.Size = new Size(12, 15);
            label16.TabIndex = 40;
            label16.Text = "*";
            toolTip1.SetToolTip(label16, "Doldurulması Zorunlu Alan");
            // 
            // label18
            // 
            label18.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label18.AutoSize = true;
            label18.ForeColor = Color.Red;
            label18.Location = new Point(332, 172);
            label18.Name = "label18";
            label18.Size = new Size(12, 15);
            label18.TabIndex = 41;
            label18.Text = "*";
            toolTip1.SetToolTip(label18, "Doldurulması Zorunlu Alan");
            // 
            // label19
            // 
            label19.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label19.AutoSize = true;
            label19.ForeColor = Color.Red;
            label19.Location = new Point(232, 108);
            label19.Name = "label19";
            label19.Size = new Size(12, 15);
            label19.TabIndex = 42;
            label19.Text = "*";
            toolTip1.SetToolTip(label19, "Doldurulması Zorunlu Alan");
            // 
            // label20
            // 
            label20.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label20.AutoSize = true;
            label20.ForeColor = Color.Red;
            label20.Location = new Point(232, 79);
            label20.Name = "label20";
            label20.Size = new Size(12, 15);
            label20.TabIndex = 43;
            label20.Text = "*";
            toolTip1.SetToolTip(label20, "Doldurulması Zorunlu Alan");
            // 
            // label21
            // 
            label21.AccessibleDescription = "Doldurulması Zorunlu Alan";
            label21.AutoSize = true;
            label21.ForeColor = Color.Red;
            label21.Location = new Point(232, 53);
            label21.Name = "label21";
            label21.Size = new Size(12, 15);
            label21.TabIndex = 44;
            label21.Text = "*";
            toolTip1.SetToolTip(label21, "Doldurulması Zorunlu Alan");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(1048, 635);
            Controls.Add(label21);
            Controls.Add(label20);
            Controls.Add(label19);
            Controls.Add(label18);
            Controls.Add(label16);
            Controls.Add(label17);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(btnDeleteExpense);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnExportCsv);
            Controls.Add(btnFilter);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Controls.Add(lblTotalExpenses);
            Controls.Add(btnAddExpense);
            Controls.Add(dtpExpenseDate);
            Controls.Add(txtExpenseDescription);
            Controls.Add(txtExpenseCategory);
            Controls.Add(txtExpenseAmount);
            Controls.Add(cmbEmployeeForExpense);
            Controls.Add(dgvExpenses);
            Controls.Add(lblTotalSalaries);
            Controls.Add(btnDeleteEmployee);
            Controls.Add(btnEditEmployee);
            Controls.Add(btnAddEmployee);
            Controls.Add(dtpHireDate);
            Controls.Add(numSalary);
            Controls.Add(txtDepartment);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(dgvEmployees);
            Name = "Form1";
            Text = "-*";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEmployees;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtDepartment;
        private NumericUpDown numSalary;
        private DateTimePicker dtpHireDate;
        private Button btnAddEmployee;
        private Button btnEditEmployee;
        private Button btnDeleteEmployee;
        private Label lblTotalSalaries;
        private DataGridView dgvExpenses;
        private ComboBox cmbEmployeeForExpense;
        private TextBox txtExpenseAmount;
        private TextBox txtExpenseCategory;
        private TextBox txtExpenseDescription;
        private DateTimePicker dtpExpenseDate;
        private Button btnAddExpense;
        private Label lblTotalExpenses;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnFilter;
        private Button btnExportCsv;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Button btnDeleteExpense;
        private Label label13;
        private ToolTip toolTip1;
        private Label label14;
        private Label label15;
        private Label label17;
        private Label label16;
        private Label label18;
        private Label label19;
        private Label label20;
        private Label label21;
    }
}
