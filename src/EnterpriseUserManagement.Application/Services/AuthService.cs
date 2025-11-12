using EnterpriseUserManagement.Application.DTOs;
using EnterpriseUserManagement.Application.DTOs.Auth;
using EnterpriseUserManagement.Application.Interfaces;
using EnterpriseUserManagement.Application.Interfaces.Persistence;
using EnterpriseUserManagement.Domain.Entities;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace EnterpriseUserManagement.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest)
        {
            var user = await _userRepository.GetUserByEmailAsync(loginRequest.Email);

            if (user == null || !VerifyPassword(loginRequest.Password, user.PasswordHash))
            {
                // In a real app, throw a specific exception to be handled by an error middleware
                return null;
            }

            var (accessToken, expiration) = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken(); // Placeholder

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                AccessTokenExpiration = expiration,
                RefreshToken = refreshToken,
                User = MapUserToDto(user)
            };
        }

        private bool VerifyPassword(string providedPassword, string storedHash)
        {
            // Placeholder for password verification logic (e.g., using BCrypt.Net)
            // For the seeded admin user, we'll just check the placeholder string.
            if (storedHash == "ADMIN_PASSWORD_HASH_PLACEHOLDER")
            {
                return providedPassword == "admin123"; // Super secure temporary password
            }
            // return BCrypt.Net.BCrypt.Verify(providedPassword, storedHash);
            return false;
        }

        private (string, DateTime) GenerateJwtToken(User user)
        {
            // Placeholder for JWT generation
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpirationInMinutes"]));

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var permissions = user.UserRoles.SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name)).Distinct().ToList();
            foreach (var permission in permissions)
            {
                claims.Add(new Claim("permission", permission));
            }

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }

        private string GenerateRefreshToken()
        {
            // Placeholder for a more secure refresh token implementation
            return Guid.NewGuid().ToString();
        }

        private UserDto MapUserToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive,
                Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList(),
                Permissions = user.UserRoles
                                .SelectMany(ur => ur.Role.RolePermissions)
                                .Select(rp => rp.Permission.Name)
                                .Distinct()
                                .ToList()
            };
        }
    }
}
