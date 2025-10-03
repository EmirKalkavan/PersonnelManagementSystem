using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonnelManagementSystem.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public decimal Amount { get; set; } // gider pozitifse negatif yaparız, tercih sana
        public string Category { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }

        public Employee Employee { get; set; }
    }
}
