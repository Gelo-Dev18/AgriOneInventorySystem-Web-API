using AgriOneInventorySystem.Application.Features.Categories.Commands.UpdateCategory;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandQuery : IRequestHandler<DeleteCategoryCommand, bool>
    {
        private readonly ICategoryRepository _categoryRepository;
        public DeleteCategoryCommandQuery(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(command.Id, cancellationToken);

            if(category == null)
            {
                return false;
            }

            _categoryRepository.Remove(category);
            await _categoryRepository.SaveChangesAsync(cancellationToken);

            return true;
        }

    }
}
