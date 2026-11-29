using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Commands.DeleteSupplier
{
    public class DeleteSupplierCommandHandler : IRequestHandler<DeleteSupplierCommand, bool>
    {
        private readonly ISupplierRepository _supplierRepository;
        public DeleteSupplierCommandHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        public async Task<bool> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplierId = await _supplierRepository.GetByIdAsync(request.Id, cancellationToken);

            if(supplierId is null)
            {
                throw new NotFoundException("Supplier not found!");
            }

            _supplierRepository.Remove(supplierId);
            await _supplierRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
