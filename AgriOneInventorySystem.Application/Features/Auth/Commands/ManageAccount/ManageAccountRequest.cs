using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands.ManageAccount
{
    public record ManageAccountRequest(string? Username, string? CurrentPassword, string? NewPassword);

}
