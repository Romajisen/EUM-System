using EnterpriseUserManagement.Application.DTOs;
using EnterpriseUserManagement.Application.DTOs.Auth;
using EnterpriseUserManagement.Application.Interfaces;
using EnterpriseUserManagement.Application.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using EnterpriseUserManagement.Domain.Entities;

namespace EnterpriseUserManagement.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserDto> CreateUserAsync(UserCreateDto userCreateDto)
        {
            // Placeholder: Hash password, map DTO to entity, save to DB
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            // Placeholder: Soft delete user
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> UpdateUserAsync(Guid id, UserUpdateDto userUpdateDto)
        {
            // Placeholder: Find user, update properties, save to DB
            throw new NotImplementedException();
        }
    }
}
