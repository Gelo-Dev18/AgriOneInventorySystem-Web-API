using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands.ManageAccount
{
    public record ManageAccountCommand(
        string CurrentUsername,
        string? NewUsername,
        string? CurrentPassword,
        string? NewPassword
    ) : IRequest<bool>;
}
