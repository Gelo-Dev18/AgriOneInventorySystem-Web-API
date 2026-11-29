using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Queries.SearchCategories
{
    public class SearchCategoriesPagedQueryHandler : IRequestHandler<SearchCategoriesPagedQuery, IEnumerable<CategoryResponseDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        public SearchCategoriesPagedQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryResponseDto>> Handle(SearchCategoriesPagedQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Search))
            {
                var all = await _categoryRepository.GetAllAsync(cancellationToken);

                return all.Select(c => new CategoryResponseDto
                (
                    c.Id,
                    c.Name,
                    c.Description
                ));
            }

            var category = await _categoryRepository.SearchAsync(request.Search.Trim(), cancellationToken);

            return category.Select(c => new CategoryResponseDto
            (
                c.Id,
                c.Name,
                c.Description
            ));
        }
    }
}
