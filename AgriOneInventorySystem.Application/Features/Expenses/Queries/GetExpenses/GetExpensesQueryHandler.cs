using AgriOneInventorySystem.Application.Common.Models;

using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Queries.GetExpenses
{
    public class GetExpensesQueryHandler : IRequestHandler<GetExpensesQuery, PagedResult<ExpensesResponseDto>>
    {
        private readonly IExpenseRepository _expenseRepository;
        public GetExpensesQueryHandler(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }
        public async Task<PagedResult<ExpensesResponseDto>> Handle(GetExpensesQuery query, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _expenseRepository.ExpensesPaginationAsync(
                    query.pagination.PageNumber,
                    query.pagination.PageSize,
                    cancellationToken);

            return new PagedResult<ExpensesResponseDto>
            {
                Items = items.Select(e => new ExpensesResponseDto(e.Id, e.Category, e.Description, e.Date, e.Amount, e.Notes)),
                TotalCount = totalCount,
                PageNumber = query.pagination.PageNumber,
                PageSize = query.pagination.PageSize
            };

        }

        
    }
}
