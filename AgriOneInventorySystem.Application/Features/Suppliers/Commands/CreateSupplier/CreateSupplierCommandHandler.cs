using AgriOneInventorySystem.Application.Common.Interfaces;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Commands.CreateSupplier
{
    public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, SupplierResponseDto>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IFileStorageService _fileStorageService;

        public CreateSupplierCommandHandler(ISupplierRepository supplierRepository, IFileStorageService fileStorageService)
        {
            _supplierRepository = supplierRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<SupplierResponseDto> Handle(CreateSupplierCommand command, CancellationToken cancellationToken)
        {
            string? imageUrl = null;

            if(command.imageFile is not null)
            {
                imageUrl = await _fileStorageService.SaveImageAsync(command.imageFile, "ProfilePic", cancellationToken);
            }

            var supplier = new Supplier
            {
                Name = command.Name,
                CompanyName = command.CompanyName,
                Address = command.Address,
                Contact = command.Contact,
                Email = command.Email,
                imageFilePath = imageUrl
            };

            _supplierRepository.Add(supplier);
            await _supplierRepository.SaveChangesAsync(cancellationToken);

            return new SupplierResponseDto(supplier.Id, supplier.Name, supplier.CompanyName, supplier.Address, supplier.Contact, supplier.Email, imageUrl);

        }
    }
}
