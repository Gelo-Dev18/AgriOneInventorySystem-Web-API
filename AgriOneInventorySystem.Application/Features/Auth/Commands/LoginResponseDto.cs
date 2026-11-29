using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands
{
    public record LoginResponseDto(string Username, string Token);
}
