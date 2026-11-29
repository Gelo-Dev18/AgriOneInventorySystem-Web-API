using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.SearchProducts
{
    public record SearchProductPagedQuery(string Search) : IRequest<IEnumerable<SearchProductResponseDto>>;

}
