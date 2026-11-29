using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale.Commands.CreateDailySales
{
    public record CreateDailySalesCommand(DateTime Date, List<SaleLineItem> Items) : IRequest<List<SalesResponseDto>>;

}
