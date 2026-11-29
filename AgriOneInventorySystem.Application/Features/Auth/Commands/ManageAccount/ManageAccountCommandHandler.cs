using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands.ManageAccount
{
    public class ManageAccountCommandHandler : IRequestHandler<ManageAccountCommand, bool>
    {
        private readonly IAuthRepository _authRepository;

        public ManageAccountCommandHandler(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<bool> Handle(ManageAccountCommand request, CancellationToken cancellationToken)
        {
            var user = await _authRepository.GetByUsernameAsync(request.CurrentUsername, cancellationToken);

            if (user is null)
            {
                return false;
            }


            var hasher = new PasswordHasher<User>();


            //Username
            if(!string.IsNullOrWhiteSpace(request.NewUsername) && request.NewUsername != user.Username)
            {
                var existingUser = await _authRepository.GetByUsernameAsync(request.NewUsername, cancellationToken);

                if(existingUser is not null && existingUser.Id != user.Id)
                {
                    return false;
                }

                user.Username = request.NewUsername;
            }

            //Password
            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                //current password is required when changing password
                if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                {
                    return false;
                }

                var passwordResult = hasher.VerifyHashedPassword(user, user.PasswordHashed, request.CurrentPassword);

                if(passwordResult == PasswordVerificationResult.Failed)
                {
                    return false;
                }

                user.PasswordHashed = hasher.HashPassword(user, request.NewPassword);

            }

            await _authRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
