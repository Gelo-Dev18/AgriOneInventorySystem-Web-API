using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Entities
{
    public class Expense
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; } = string.Empty;     // "Salary", "Rental", "Other"
        public string Description { get; set; } = string.Empty;  // halimbawa: "Sahod, main store, Oct 1-15"
        public decimal Amount { get; set; }
        public string? Notes { get; set; }
    }
}
