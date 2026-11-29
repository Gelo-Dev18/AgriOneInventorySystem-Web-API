using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Queries.SearchExpenses
{
    public class SearchExpensesPagedQueryHandler : IRequestHandler<SearchExpensesPagedQuery, IEnumerable<ExpensesResponseDto>>
    {
        private readonly IExpenseRepository _expenseRepository;
        public SearchExpensesPagedQueryHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }
        public async Task<IEnumerable<ExpensesResponseDto>> Handle(SearchExpensesPagedQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.Search))
            {
                var all = await _expenseRepository.GetAllAsync(cancellationToken);

                return all.Select(e => new ExpensesResponseDto(
                        e.Id,
                        e.Category,
                        e.Description,
                        e.Date,
                        e.Amount,
                        e.Notes
                    ));
            }

            var expenses = await _expenseRepository.SearchAsync(request.Search.Trim(), cancellationToken);
            
            return expenses.Select(e => new ExpensesResponseDto(
                        e.Id,
                        e.Category,
                        e.Description,
                        e.Date,
                        e.Amount,
                        e.Notes
                    ));

        }
    }
}
