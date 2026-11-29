using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches
{
    public record StockBatchLookUpDto
        (int Id, int QuantityReceived, int QuantityRemaining, DateTime DateReceived, DateTime? ExpirationDate, int ProductId);

}
