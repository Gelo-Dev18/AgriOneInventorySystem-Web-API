using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands.RecoverPassword
{
    public class RecoverPasswordCommandHandler : IRequestHandler<RecoverPasswordCommand, bool>
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _config;

        public RecoverPasswordCommandHandler(IAuthRepository authRepository, IConfiguration config)
        {
            _authRepository = authRepository;
            _config = config;
        }

        public async Task<bool> Handle(RecoverPasswordCommand request, CancellationToken cancellationToken)
        {
            var expectedKey = _config["Auth:RecoveryKey"];

            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                return false;
            }

            var keysMatch = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(request.RecoveryKey),
                Encoding.UTF8.GetBytes(expectedKey));

            if (!keysMatch)
            {
                return false;
            }

            var user = await _authRepository.GetByUsernameAsync(request.Username, cancellationToken);
            
            if(user is null)
            {
                return false;
            }

            user.PasswordHashed = new PasswordHasher<User>().HashPassword(user, request.NewPassword);
            await _authRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
