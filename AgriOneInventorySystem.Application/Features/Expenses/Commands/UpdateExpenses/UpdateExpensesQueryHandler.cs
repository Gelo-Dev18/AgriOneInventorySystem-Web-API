using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Application.Features.Expenses.Commands.CreateExpenses;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Commands.UpdateExpenses
{
    public class UpdateExpensesQueryHandler : IRequestHandler<UpdateExpensesQuery, ExpensesResponseDto>
    {
        private readonly IExpenseRepository _expenseRepository;
        public UpdateExpensesQueryHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task<ExpensesResponseDto> Handle(UpdateExpensesQuery request, CancellationToken cancellationToken)
        {
            var expenses = await _expenseRepository.GetByIdAsync(request.Id, cancellationToken);
            if (expenses is null)
                throw new NotFoundException("expense does not found!");

            expenses.Category = request.Category;
            expenses.Description = request.Description;
            expenses.Date = DateTime.SpecifyKind(request.Date.Date, DateTimeKind.Utc);
            expenses.Amount = request.Amount;
            expenses.Notes = request.Notes;

            _expenseRepository.Update(expenses);
            await _expenseRepository.SaveChangesAsync(cancellationToken);

            return new ExpensesResponseDto(
                expenses.Id,
                expenses.Category,
                expenses.Description,
                expenses.Date,
                expenses.Amount,
                expenses.Notes
             );
        }
    }
}
