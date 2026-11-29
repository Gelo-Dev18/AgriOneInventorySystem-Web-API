using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommandQuery : IRequestHandler<UpdateCategoryCommand, CategoryResponseDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        public UpdateCategoryCommandQuery(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryResponseDto> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(command.Id, cancellationToken);

            if(category == null)
            {
                throw new NotFoundException("Category not found.");

            }

            var nameExisted = await _categoryRepository.ExistsAsync(command.Id, command.Name, cancellationToken);
            if (nameExisted)
            {
                throw new BadRequestException("Category Name is existed");
            }

            category.Name = command.Name;
            category.Description = command.Description;

            _categoryRepository.Update(category);
            await _categoryRepository.SaveChangesAsync(cancellationToken);

            return new CategoryResponseDto(category.Id, category.Name, category.Description);
        }

    }
}
