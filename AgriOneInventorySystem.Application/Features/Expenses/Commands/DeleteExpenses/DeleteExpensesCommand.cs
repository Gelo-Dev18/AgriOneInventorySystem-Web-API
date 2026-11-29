using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Expenses.Commands.DeleteExpenses
{
    public record DeleteExpensesCommand(int Id) : IRequest<bool>;

}
