using AgriOneInventorySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Common.Interfaces
{
    public interface IAuthTokenService
    {
        string GenerateAuthToken(User user);
    }
}
