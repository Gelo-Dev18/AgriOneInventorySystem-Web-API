using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands.RecoverPassword
{
    public record RecoverPasswordCommand(string Username, string RecoveryKey, string NewPassword) : IRequest<bool>;

}
