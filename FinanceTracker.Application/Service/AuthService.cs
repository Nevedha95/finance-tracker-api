using FinanceTracker.Application.DTOs.User;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Application.Middleware;
using FinanceTracker.DomainEntitites.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTracker.Application.Service
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher _hasher;
        private readonly IUserRepository _userRepository;
        public AuthService(ITokenService tokenService, IPasswordHasher passwordHasher, IUserRepository userRepository)
        {
            _tokenService = tokenService;
            _hasher = passwordHasher;
            _userRepository = userRepository;
        }
        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            //Step1: Get the useremail and verify if the user exists
            var user = await _userRepository.GetUserByEmailAsync(dto.Email);
            if (user == null)
            {
                throw new UnauthorizedException("Invalid email or password");
            }
           
                //Step2: check for the password hash and compare it with the stored hash
                var isPasswordValid= _hasher.VerifyPassword(dto.Password, user.PasswordHash);
                if (!isPasswordValid)
                {
                    throw new UnauthorizedException("Invalid email or password");

                }
                
               
            
            return new LoginResponseDto
            {
                //Step3: Generate Token

                Token = _tokenService.GenerateToken(user.UserId, user.Email),
                Name = $"{user.FirstName} {user.LastName}",
                Email = user.Email
            };

        }
        public async Task RegisterAsync(RegisterDto registerDto)
        {
            //Step 1: Get the user by email (check if the user exists)
            var user = await _userRepository.UserExistsAsync(registerDto.Email);
            if (user)
            {
                throw new ValidationException("User already exist");
            }
            //Step 2: Hash the password and compare it with the stored hash
            var passwordHash = _hasher.HashPassword(registerDto.Password);
            //Step 3: Create a new user and save it to the database
            var userToCreate = new User
            {
                UserId = Guid.NewGuid(),
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow,
                Currency = "GBP",
                IsActive = true,
                
            };
           await _userRepository.AddUserAsync(userToCreate);
            await _userRepository.SaveChangesasync();

        }
    }
}
