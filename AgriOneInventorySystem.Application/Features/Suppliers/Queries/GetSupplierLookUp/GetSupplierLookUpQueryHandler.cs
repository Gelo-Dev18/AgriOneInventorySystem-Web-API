using AgriOneInventorySystem.Application.Features.Categories;
using AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategoryLookup;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplierLookUp
{
    public class GetSupplierLookUpQueryHandler : IRequestHandler<GetSupplierLookUpQuery, IEnumerable<SupplierLookUpDto>>
    {
        private readonly ISupplierRepository _supplierRepository;
        public GetSupplierLookUpQueryHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }
        public async Task<IEnumerable<SupplierLookUpDto>> Handle(GetSupplierLookUpQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetAllAsync(cancellationToken);

            return supplier.OrderBy(s => s.Name).Select(s => new SupplierLookUpDto(s.Id, s.Name, s.CompanyName));
        }

    }
}
