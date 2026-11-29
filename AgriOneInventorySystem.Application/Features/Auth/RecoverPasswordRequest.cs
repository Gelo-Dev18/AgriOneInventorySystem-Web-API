using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth
{
    public record RecoverPasswordRequest(string Username, string RecoveryKey, string NewPassword);

}
