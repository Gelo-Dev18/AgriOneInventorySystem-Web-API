using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockMovements
{
    public record StockMovementResponseDto(
        int Id,
        int ProductId,
        string ProductName,      
        string Type,             
        decimal Quantity,
        DateTime? Date,
        DateTime? BatchDateReceived,
        int? ReferenceId,
        decimal KgPerSack
    );
}
