using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers.Commands.UpdateSupplier
{
    public record UpdateSupplierCommand(int Id, string Name, string CompanyName, string? Address, string? Contact,
        string? Email, IFormFile? imageFile) : IRequest<SupplierResponseDto>;

}
