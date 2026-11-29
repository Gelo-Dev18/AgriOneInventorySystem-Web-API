using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Queries.SearchSupplier
{
    public class SearchSupplierPagedQueryHandler : IRequestHandler<SearchSupplierPagedQuery, IEnumerable<SupplierResponseDto>>
    {
        private readonly ISupplierRepository _supplierRepository;

        public SearchSupplierPagedQueryHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }
        public async Task<IEnumerable<SupplierResponseDto>> Handle(SearchSupplierPagedQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Search))
            {
                var all = await _supplierRepository.GetAllAsync(cancellationToken);

                return all.Select(c => new SupplierResponseDto(
                    c.Id,
                    c.Name,
                    c.CompanyName,
                    c.Address,
                    c.Contact,
                    c.Email,
                    c.imageFilePath
                ));
            }

            var category = await _supplierRepository.SearchAsync(request.Search.Trim(), cancellationToken);

            return category.Select(c => new SupplierResponseDto
            (
                c.Id,
                c.Name,
                c.CompanyName,
                c.Address,
                c.Contact,
                c.Email,
                c.imageFilePath
            ));
        }
    }
}
