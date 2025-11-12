using EnterpriseUserManagement.Application.DTOs.Auth;
using System.Threading.Tasks;

namespace EnterpriseUserManagement.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest);
    }
}
