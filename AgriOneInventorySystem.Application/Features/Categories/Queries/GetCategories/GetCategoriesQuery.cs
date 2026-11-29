using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategories
{
    public record GetCategoriesQuery(PaginationParameters Pagination) : IRequest<PagedResult<CategoryResponseDto>>;
    
}
