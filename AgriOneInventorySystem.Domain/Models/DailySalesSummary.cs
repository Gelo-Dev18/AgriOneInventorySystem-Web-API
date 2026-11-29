using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Models
{
    public record DailySalesSummary(DateTime Date, decimal TotalKgSold, decimal TotalSales);
}
