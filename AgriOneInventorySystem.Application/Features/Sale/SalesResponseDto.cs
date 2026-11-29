using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale
{
    public record SalesResponseDto(int Id, decimal QuantitySold, decimal PriceAtSaleTime, decimal TotalAmount, DateTime Date, int ProductId);

}
