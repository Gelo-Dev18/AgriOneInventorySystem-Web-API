using AgriOneInventorySystem.Application.Features.StockBatches;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale.Queries.GetSalesByDate
{
    public record GetSalesByDateQuery(DateTime Date) : IRequest<List<SalesByDateResponseDto>>;
}
