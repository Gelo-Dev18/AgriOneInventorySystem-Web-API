using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategoriesById
{
    public class GetCategoriesByIdQueryHandler : IRequestHandler<GetCategoriesByIdQuery, CategoryResponseDto?>
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetCategoriesByIdQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryResponseDto?> Handle(GetCategoriesByIdQuery query, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(query.Id, cancellationToken);

            if(category is null)
            {
                return null;
            }
            // GetById — iisang Category lang, iisang CategoryResponseDto lang
            return new CategoryResponseDto(category.Id, category.Name, category.Description);
        }

    }
}
