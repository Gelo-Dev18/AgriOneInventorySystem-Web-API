using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplierById
{
    public record GetSupplierByIdQuery(int Id) : IRequest<SupplierResponseDto>;

}
