using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Commands.DeleteExpenses
{
    public class DeleteExpensesCommandHandler : IRequestHandler<DeleteExpensesCommand, bool>
    {
        private readonly IExpenseRepository _expenseRepository;
        public DeleteExpensesCommandHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task<bool> Handle(DeleteExpensesCommand request, CancellationToken cancellationToken)
        {
            var expense = await _expenseRepository.GetByIdAsync(request.Id, cancellationToken);
            if(expense is null)
            {
                throw new NotFoundException("Expense does not found!");
            }

            _expenseRepository.Remove(expense);
            await _expenseRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
