using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.GetProductsById
{
    public record GetProductByIdQuery(int Id) : IRequest<ProductResponseDto>;
}
