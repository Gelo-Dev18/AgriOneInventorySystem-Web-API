using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Commands.UpdateExpenses
{
    public record UpdateExpensesQuery(int Id, string Category, string Description, DateTime Date, decimal Amount, string? Notes) : IRequest<ExpensesResponseDto>;

}
