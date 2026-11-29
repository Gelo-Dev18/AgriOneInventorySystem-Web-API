using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Queries.SearchSupplier
{
    public record SearchSupplierPagedQuery(string Search) : IRequest<IEnumerable<SupplierResponseDto>>;

}
