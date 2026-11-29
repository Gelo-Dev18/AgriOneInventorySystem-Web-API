using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategoryLookup
{
    public class GetCategoryLookupQueryHandler : IRequestHandler<GetCategoryLookupQuery, IEnumerable<CategoryLookUpDto>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryLookupQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryLookUpDto>> Handle(GetCategoryLookupQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllAsync(cancellationToken);

            return categories.OrderBy(c => c.Name).Select(c => new CategoryLookUpDto(c.Id, c.Name));
        }
    }
}
