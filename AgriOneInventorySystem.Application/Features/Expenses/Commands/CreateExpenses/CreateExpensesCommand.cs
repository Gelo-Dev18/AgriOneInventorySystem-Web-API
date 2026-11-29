using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Commands.CreateExpenses
{
    public record CreateExpensesCommand(string Category, string Description, DateTime Date, decimal Amount, string? Notes) : IRequest<ExpensesResponseDto>;

}
