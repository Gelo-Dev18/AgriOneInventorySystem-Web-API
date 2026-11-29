using MediatR;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Queries.SearchCategories
{
    public record SearchCategoriesPagedQuery(string Search) : IRequest<IEnumerable<CategoryResponseDto>>;
    
}
