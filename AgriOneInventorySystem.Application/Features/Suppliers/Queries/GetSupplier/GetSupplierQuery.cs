using AgriOneInventorySystem.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplier
{
    public record GetSupplierQuery(PaginationParameters pagination) : IRequest<PagedResult<SupplierResponseDto>>;

}
