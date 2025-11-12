using EnterpriseUserManagement.Application.DTOs;
using EnterpriseUserManagement.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnterpriseUserManagement.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> CreateUserAsync(UserCreateDto userCreateDto);
        Task<bool> UpdateUserAsync(Guid id, UserUpdateDto userUpdateDto);
        Task<bool> DeleteUserAsync(Guid id);
    }
}
