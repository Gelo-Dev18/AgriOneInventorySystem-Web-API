using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockMovements
{
    public record StockMovementByProductResponseDto(
        int Id,
        int ProductId,
        string ProductName,
        string Type,
        int Quantity,
        DateTime? Date,
        int StockBatchId,
        int? ReferenceId
    );

}
