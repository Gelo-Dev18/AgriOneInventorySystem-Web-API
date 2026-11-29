using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Application.Common.Interfaces;
using AgriOneInventorySystem.Application.Features.Suppliers.Commands.CreateSupplier;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Commands.UpdateSupplier
{
    public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, SupplierResponseDto>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IFileStorageService _fileStorageService;

        public UpdateSupplierCommandHandler(ISupplierRepository supplierRepository, IFileStorageService fileStorageService)
        {
            _supplierRepository = supplierRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<SupplierResponseDto> Handle(UpdateSupplierCommand command, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetByIdAsync(command.Id, cancellationToken);

            if(supplier is null)
            {
                throw new NotFoundException("Supplier Not Found");
            }   


            string? imageUrl = null;

            if (command.imageFile is not null)
            {
                imageUrl = await _fileStorageService.SaveImageAsync(command.imageFile, "ProfilePic", cancellationToken);
                supplier.imageFilePath = imageUrl;

            }

            supplier.Name = command.Name;
            supplier.CompanyName = command.CompanyName;
            supplier.Address = command.Address;
            supplier.Email = command.Email;
            supplier.Contact = command.Contact;

            _supplierRepository.Update(supplier);
            await _supplierRepository.SaveChangesAsync(cancellationToken);

            return new SupplierResponseDto
            (
                supplier.Id, 
                supplier.Name,
                supplier.CompanyName, 
                supplier.Address, 
                supplier.Contact, 
                supplier.Email, 
                supplier.imageFilePath
            );

        }
    }
}
