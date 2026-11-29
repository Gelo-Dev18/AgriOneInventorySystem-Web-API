using AgriOneInventorySystem.Application.Common.Interfaces;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands.Login
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginResponseDto?>
    {
        private readonly IAuthRepository _authRepository;
        private readonly IAuthTokenService _tokenService;

        public LoginUserCommandHandler(IAuthRepository authRepository, IAuthTokenService tokenService)
        {
            _authRepository = authRepository;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto?> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _authRepository.GetByUsernameAsync(request.Username, cancellationToken);

            if(user is null)
            {
                return null;
            }

            if(new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHashed, request.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }

            var token = _tokenService.GenerateAuthToken(user);

            return new LoginResponseDto(user.Username, token);
        }
    }
}
