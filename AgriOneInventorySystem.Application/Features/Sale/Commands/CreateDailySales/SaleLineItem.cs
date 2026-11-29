using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale.Commands.CreateDailySales
{
    public record SaleLineItem(int ProductId, string Unit, decimal Quantity, decimal UnitPrice); // Unit: "Kg" o "Sack"

}
