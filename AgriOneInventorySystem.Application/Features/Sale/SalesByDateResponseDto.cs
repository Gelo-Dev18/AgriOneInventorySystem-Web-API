using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale
{
    public record SalesByDateResponseDto(
        string ProductName,
        decimal QuantityKg, 
        decimal TotalAmount,
        decimal KgPerSack
    );
}
