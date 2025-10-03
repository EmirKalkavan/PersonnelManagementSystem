using System;
using System.Linq;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using PersonnelManagementSystem.Data;
using PersonnelManagementSystem.Models;
using System.IO;
using System.Text;

namespace PersonnelManagementSystem
{
    public partial class Form1 : Form
    {
        private readonly PersonnelDbContext _context;

        public Form1()
        {
            InitializeComponent();

            var cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            var optionsBuilder = new DbContextOptionsBuilder<PersonnelDbContext>();
            optionsBuilder.UseSqlServer(cs);
            _context = new PersonnelDbContext(optionsBuilder.Options);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadExpenses();
            PopulateEmployeeCombo();
        }

        private void LoadEmployees()
        {
            var list = _context.Employees
                .AsNoTracking()
                .Select(e => new
                {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.Department,
                    e.Salary,
                    e.HireDate
                }).ToList();

            dgvEmployees.DataSource = list;

            // Toplam maaþ
            var totalSalary = _context.Employees.Sum(x => (decimal?)x.Salary) ?? 0m;
            lblTotalSalaries.Text = $"Toplam Maaþ: {totalSalary:C2}";
        }

        private void LoadExpenses()
        {
            var q = _context.Expenses.Include(x => x.Employee)
                    .OrderByDescending(x => x.Date)
                    .Select(x => new
                    {
                        x.Id,
                        EmployeeName = x.Employee.FirstName + " " + x.Employee.LastName,
                        x.Amount,
                        x.Category,
                        x.Description,
                        x.Date
                    }).ToList();

            dgvExpenses.DataSource = q;

            var totalExpenses = _context.Expenses.Sum(x => (decimal?)x.Amount) ?? 0m;
            lblTotalExpenses.Text = $"Toplam Harcama: {totalExpenses:C2}";
        }

        private void PopulateEmployeeCombo()
        {
            var employees = _context.Employees.AsNoTracking().OrderBy(e => e.FirstName).ToList();
            cmbEmployeeForExpense.DataSource = employees;
            cmbEmployeeForExpense.DisplayMember = "FirstName";
            cmbEmployeeForExpense.ValueMember = "Id";
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            var emp = new Employee
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Department = txtDepartment.Text.Trim(),
                Salary = numSalary.Value,
                HireDate = dtpHireDate.Value.Date
            };
            _context.Employees.Add(emp);
            _context.SaveChanges();
            LoadEmployees();
            PopulateEmployeeCombo();
        }

        private void btnEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null) return;
            int id = (int)dgvEmployees.CurrentRow.Cells["Id"].Value;
            var emp = _context.Employees.FirstOrDefault(x => x.Id == id);
            if (emp == null) return;

            emp.FirstName = txtFirstName.Text.Trim();
            emp.LastName = txtLastName.Text.Trim();
            emp.Department = txtDepartment.Text.Trim();
            emp.Salary = numSalary.Value;
            emp.HireDate = dtpHireDate.Value.Date;

            _context.SaveChanges();
            LoadEmployees();
            PopulateEmployeeCombo();
        }

        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null) return;
            int id = (int)dgvEmployees.CurrentRow.Cells["Id"].Value;
            var emp = _context.Employees.Include(x => x.Expenses).FirstOrDefault(x => x.Id == id);
            if (emp == null) return;

            // Eðer iþlemler varsa önce sil / onay iste
            if (emp.Expenses.Any())
            {
                var res = MessageBox.Show("Bu personelin harcamalarý var. Hepsini silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo);
                if (res != DialogResult.Yes) return;
                _context.Expenses.RemoveRange(emp.Expenses);
            }

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            LoadEmployees();
            LoadExpenses();
            PopulateEmployeeCombo();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            if (cmbEmployeeForExpense.SelectedValue == null) { MessageBox.Show("Çalýþan seçin"); return; }
            if (!decimal.TryParse(txtExpenseAmount.Text, out decimal amount)) { MessageBox.Show("Geçerli miktar girin"); return; }

            int empId = (int)cmbEmployeeForExpense.SelectedValue;
            var expense = new Expense
            {
                EmployeeId = empId,
                Amount = amount,
                Category = txtExpenseCategory.Text.Trim(),
                Description = txtExpenseDescription.Text.Trim(),
                Date = dtpExpenseDate.Value
            };
            _context.Expenses.Add(expense);
            _context.SaveChanges();

            LoadExpenses();
            LoadEmployees();
            txtExpenseAmount.Clear();
            txtExpenseCategory.Clear();
            txtExpenseDescription.Clear();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);

            var list = _context.Expenses.Include(x => x.Employee)
                .Where(x => x.Date >= from && x.Date <= to)
                .Select(x => new
                {
                    x.Id,
                    EmployeeName = x.Employee.FirstName + " " + x.Employee.LastName,
                    x.Amount,
                    x.Category,
                    x.Description,
                    x.Date
                }).ToList();

            dgvExpenses.DataSource = list;
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            // Basit CSV export (dgvExpenses)
            using (var sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "expenses.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                ExportDataGridViewToCsv(dgvExpenses, sfd.FileName);
                MessageBox.Show("Export tamamlandý.");
            }
        }

        private void ExportDataGridViewToCsv(DataGridView dgv, string path)
        {
            var sb = new StringBuilder();

            var headers = dgv.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText).ToArray();
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value?.ToString().Replace("\"", "\"\"")}\"").ToArray();
                sb.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        
        private void btnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir harcama seçin.");
                return;
            }

            int expenseId = (int)dgvExpenses.CurrentRow.Cells["Id"].Value;
            var expense = _context.Expenses.FirstOrDefault(x => x.Id == expenseId);

            if (expense == null)
            {
                MessageBox.Show("Harcama bulunamadý.");
                return;
            }

            var confirm = MessageBox.Show("Bu harcamayý silmek istediðinize emin misiniz?",
                                          "Onay",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _context.Expenses.Remove(expense);
                _context.SaveChanges();
                MessageBox.Show("Harcama silindi.");
                LoadExpenses(); // tabloyu güncelle
            }
        }
    }
}
