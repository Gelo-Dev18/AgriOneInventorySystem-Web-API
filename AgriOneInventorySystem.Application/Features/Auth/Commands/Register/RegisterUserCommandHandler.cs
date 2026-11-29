using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Auth.Commands.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserDto?>
    {
        private readonly IRegisterRepository _registerRepository;

        public RegisterUserCommandHandler(IRegisterRepository registerRepository)
        {
            _registerRepository = registerRepository;
        }

        public async Task<RegisterUserDto?> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _registerRepository.GetByUsernameAsync(request.Username, cancellationToken);

            if(existingUser is not null)
            {
                throw new BadRequestException("Username already Exists");
            }

            var user = new User
            {
                Username = request.Username,
                

            };

            user.Role = "Admin";

            var hashedPassword = new PasswordHasher<User>().HashPassword(user, request.Password);
            user.PasswordHashed = hashedPassword;


            _registerRepository.Add(user);
            await _registerRepository.SaveChangesAsync(cancellationToken);

            return new RegisterUserDto(user.Id, user.Username);

        }
    }
}
