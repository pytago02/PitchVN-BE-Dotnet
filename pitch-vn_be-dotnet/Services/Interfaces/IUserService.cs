using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.DTOs.User;

namespace pitch_vn_be_dotnet.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task<UserDto> CreateUserAsync(CreateUserDto createDto);
        Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserDto updateDto);
        Task<bool> DeleteUserAsync(Guid id);
    }
}
