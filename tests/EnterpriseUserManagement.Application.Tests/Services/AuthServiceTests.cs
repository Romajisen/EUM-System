using EnterpriseUserManagement.Application.DTOs.Auth;
using EnterpriseUserManagement.Application.Interfaces.Persistence;
using EnterpriseUserManagement.Application.Services;
using EnterpriseUserManagement.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EnterpriseUserManagement.Application.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _configurationMock = new Mock<IConfiguration>();

            // Mock configuration for JWT settings
            var jwtSettingsStub = new Dictionary<string, string>
            {
                {"Secret", "a-super-secret-key-that-is-long-enough"},
                {"Issuer", "test.issuer"},
                {"Audience", "test.audience"},
                {"ExpirationInMinutes", "60"}
            };
            var configurationSectionStub = new Mock<IConfigurationSection>();
            configurationSectionStub.Setup(x => x.Value).Returns(jwtSettingsStub["Secret"]);

            var configurationStub = new Mock<IConfiguration>();
            configurationStub.Setup(c => c.GetSection(It.IsAny<string>())).Returns(configurationSectionStub.Object);


            _authService = new AuthService(_userRepositoryMock.Object, configurationStub.Object);
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ShouldReturnLoginResponse()
        {
            // Arrange
            var loginRequest = new LoginRequestDto { Email = "test@example.com", Password = "admin123" };
            var user = new User
            {
                Id = System.Guid.NewGuid(),
                Email = "test@example.com",
                PasswordHash = "ADMIN_PASSWORD_HASH_PLACEHOLDER",
                IsActive = true,
                UserRoles = new List<UserRole>()
            };

            _userRepositoryMock.Setup(repo => repo.GetUserByEmailAsync(loginRequest.Email))
                .ReturnsAsync(user);

            // Act
            var result = await _authService.LoginAsync(loginRequest);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.AccessToken);
            Assert.Equal(user.Email, result.User.Email);
        }

        [Fact]
        public async Task LoginAsync_WithInvalidCredentials_ShouldReturnNull()
        {
            // Arrange
            var loginRequest = new LoginRequestDto { Email = "wrong@example.com", Password = "wrongpassword" };

            _userRepositoryMock.Setup(repo => repo.GetUserByEmailAsync(loginRequest.Email))
                .ReturnsAsync((User)null);

            // Act
            var result = await _authService.LoginAsync(loginRequest);

            // Assert
            Assert.Null(result);
        }
    }
}
