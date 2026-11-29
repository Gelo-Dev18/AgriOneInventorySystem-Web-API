using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Commands.CreateExpenses
{
    public class CreateExpensesCommandHandler : IRequestHandler<CreateExpensesCommand, ExpensesResponseDto>
    {
        private readonly IExpenseRepository _expenseRepository;
        public CreateExpensesCommandHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task<ExpensesResponseDto> Handle(CreateExpensesCommand request, CancellationToken cancellationToken)
        {
            var expenses = new Expense
            {
                Category = request.Category,
                Description = request.Description,
                Date = DateTime.SpecifyKind(request.Date.Date, DateTimeKind.Utc),
                Amount = request.Amount,
                Notes = request.Notes
            };

            _expenseRepository.Add(expenses);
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
