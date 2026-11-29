using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches
{
    public record StockOverviewDto(int ProductId, string ProductName, int ReorderLevel, decimal CurrentStock, DateTime? NearestExpiry, string Status, decimal KgPerSack
                );

}
