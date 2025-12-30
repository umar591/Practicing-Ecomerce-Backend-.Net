using Microsoft.EntityFrameworkCore;
using Ecomerce.Data;
using Ecomerce.Services;
using Ecomerce.Models;
using Ecomerce.DTOs.Auth;
using Ecomerce.Enums;
using Ecomerce.Helper;
using BCrypt.Net;
using Ecomerce.Services.Interfaces;
using Ecomerce.Exceptions;

namespace Ecomerce.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JWTGenerate _jwtGenerateToken;

        public AuthService(AppDbContext context, JWTGenerate jwtGenerateToken)
        {
            _context = context;
            _jwtGenerateToken = jwtGenerateToken;
        }

        public async Task<object> RegisterUserAsync(UserRegisterDto dto)
        {
            
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                throw new ApiException("User already exists with this email.", 400);
            }

            
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Password = passwordHash,
                UserRole = UserRoleEnum.User
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            
            return new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Phone,
                user.Address,
                user.UserRole
            };
        }

        public async Task<object> LoginAsync(UserLogingDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            {
                throw new ApiException("Invalid email or password.", 401);
            }

            var token = _jwtGenerateToken.GenerateToken(user);

           
            return new
            {
                Token = token,
                user.Name,
                user.Email,
                user.Phone,
                user.Address,
                user.UserRole
            };
        }
    }
}