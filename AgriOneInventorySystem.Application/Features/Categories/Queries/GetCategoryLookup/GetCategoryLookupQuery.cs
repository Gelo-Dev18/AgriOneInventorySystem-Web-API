using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategoryLookup
{
    public record GetCategoryLookupQuery : IRequest<IEnumerable<CategoryLookUpDto>>;

}
