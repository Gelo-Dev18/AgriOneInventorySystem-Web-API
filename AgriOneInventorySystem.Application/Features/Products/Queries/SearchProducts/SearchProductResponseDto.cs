using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.SearchProducts
{
    public record SearchProductResponseDto(int Id, string ProductName, decimal UnitPrice, decimal DealerPrice, decimal SRP, decimal KgPerSack, decimal PricePerKg,
        int CategoryId, string CategoryName, int SupplierId, string SupplierName,
        int ReOrder, string? ImageUrl
    );
}
