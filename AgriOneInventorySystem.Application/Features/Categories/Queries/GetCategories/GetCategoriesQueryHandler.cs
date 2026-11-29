using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategories
{
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, PagedResult<CategoryResponseDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<PagedResult<CategoryResponseDto>> Handle(GetCategoriesQuery query, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _categoryRepository.CategoryPaginationAsync(
                query.Pagination.PageNumber,
                query.Pagination.PageSize,
                cancellationToken);

            // GetAll — loop sa maraming Category, gumagawa ng maraming CategoryResponseDto
            return new PagedResult<CategoryResponseDto>
            {
                Items = items.Select(c => new CategoryResponseDto(c.Id, c.Name, c.Description)),
                TotalCount = totalCount,
                PageNumber = query.Pagination.PageNumber,
                PageSize = query.Pagination.PageSize
            };
        }

    }
}
