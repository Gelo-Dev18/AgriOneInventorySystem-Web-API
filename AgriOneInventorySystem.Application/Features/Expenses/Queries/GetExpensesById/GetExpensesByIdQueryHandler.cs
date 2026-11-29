using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Queries.GetExpensesById
{
    public class GetExpensesByIdQueryHandler : IRequestHandler<GetExpensesByIdQuery, ExpensesResponseDto>
    {
        private readonly IExpenseRepository _expenseRepository;
        public GetExpensesByIdQueryHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task<ExpensesResponseDto> Handle(GetExpensesByIdQuery request, CancellationToken cancellationToken)
        {
            var expense = await _expenseRepository.GetByIdAsync(request.Id, cancellationToken);
            if(expense is null)
            {
                throw new NotFoundException("Expense id does not found");
            }

            return new ExpensesResponseDto(
                expense.Id,
                expense.Category,
                expense.Description,
                expense.Date,
                expense.Amount,
                expense.Notes
            );

        }
    }
}
