using AgriOneInventorySystem.Application.Features.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Commands.ReceiveStock
{
    public record ReceiveStockCommand(decimal SacksReceived, DateTime DateReceived, DateTime ExpirationDate, int ProductId)
            : IRequest<StockBatchResponseDto>;

}
