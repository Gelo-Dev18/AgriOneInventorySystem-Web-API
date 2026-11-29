using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products
{
    public record ProductResponseDto
    (
        int Id,
        string ProductName,
        decimal UnitPrice,
        decimal DealerPrice,
        decimal SRP,
        decimal KgPerSack,
        decimal PricePerKg,
        int CategoryId,
        int SupplierId,
        int ReOrder,
        string? ImageUrl
    );

}
