using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products
{
    public record ProductLookUpResponseDto(
        int Id,
        string ProductName,
        decimal UnitPrice,
        decimal DealerPrice,
        decimal SRP,
        decimal KgPerSack,
        decimal PricePerKg,
        int ReOrder,
        string? ImageUrl);

}
