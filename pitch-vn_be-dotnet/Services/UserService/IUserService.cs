using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.User;

namespace pitch_vn_be_dotnet.Services.UserService
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(Guid id);
        Task<User> CreateAsync(CreateUserDto dto);
        Task<User> UpdateAsync(Guid id, UpdateUserDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
