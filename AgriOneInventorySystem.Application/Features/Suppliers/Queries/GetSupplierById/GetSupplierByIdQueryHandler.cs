using AgriOneInventorySystem.Application.Features.Suppliers.Commands;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplierById
{
    public class GetSupplierByIdQueryHandler : IRequestHandler<GetSupplierByIdQuery, SupplierResponseDto>
    {
        
        private readonly ISupplierRepository _supplierRepository;
        public GetSupplierByIdQueryHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        public async Task<SupplierResponseDto> Handle(GetSupplierByIdQuery command, CancellationToken cancellationToken)
        {
            var categoryId = await _supplierRepository.GetByIdAsync(command.Id, cancellationToken);

            if(categoryId is null)
            {
                return null;
            }

            return new SupplierResponseDto
            (
                categoryId.Id,
                categoryId.Name,
                categoryId.CompanyName,
                categoryId.Address,
                categoryId.Contact,
                categoryId.Email,
                categoryId.imageFilePath
            );

        }


    }
}
