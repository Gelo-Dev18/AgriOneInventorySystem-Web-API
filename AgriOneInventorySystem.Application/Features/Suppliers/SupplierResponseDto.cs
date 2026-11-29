using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Suppliers
{
    public record SupplierResponseDto(int Id, string Name, string CompanyName, string? Address, string? Contact, string? Email, string? ImageUrl);

}
