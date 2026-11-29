using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplier
{
    public class GetSupplierQueryHandler : IRequestHandler<GetSupplierQuery, PagedResult<SupplierResponseDto>>
    {
        private readonly ISupplierRepository _supplierRepository;
        public GetSupplierQueryHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }
        public async Task<PagedResult<SupplierResponseDto>> Handle(GetSupplierQuery query, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _supplierRepository.SupplierPaginationAsync(
                query.pagination.PageNumber,
                query.pagination.PageSize,
                cancellationToken);

            return new PagedResult<SupplierResponseDto>
            {
                Items = items.Select(s => new SupplierResponseDto(s.Id, s.Name, s.CompanyName, s.Address, s.Contact, s.Email, s.imageFilePath)),
                TotalCount = totalCount,
                PageNumber = query.pagination.PageNumber,
                PageSize = query.pagination.PageSize
            };
        }
    }
}
