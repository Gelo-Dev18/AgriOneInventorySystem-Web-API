using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Commands.UpdateCategory
{
    public record UpdateCategoryCommand(int Id, string Name, string Description) : IRequest<CategoryResponseDto>;
    
}
