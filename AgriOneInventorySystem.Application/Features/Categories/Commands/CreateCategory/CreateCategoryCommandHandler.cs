using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryResponseDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryResponseDto> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
        {
            var nameExisted = await _categoryRepository.CategoryExistAsync(command.Name, cancellationToken);
            if (nameExisted)
            {
                throw new BadRequestException("Category Name is existed");
            }

            var category = new Category
            {
                Name = command.Name,
                Description = command.Description
            };

            _categoryRepository.Add(category);
            await _categoryRepository.SaveChangesAsync(cancellationToken);

            return new CategoryResponseDto(category.Id, category.Name, category.Description);

        }
    }
}
