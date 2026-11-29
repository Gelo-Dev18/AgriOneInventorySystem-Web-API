using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.GetProductLookUp
{
    public record GetProductLookUpQuery : IRequest<IReadOnlyCollection<ProductLookUpResponseDto>>;

}
