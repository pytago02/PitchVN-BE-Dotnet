using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.User;

namespace pitch_vn_be_dotnet.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> CreateAsync(CreateUserDto dto)
        {
            var entity = new User
            {
                Username = dto.Username,
                PasswordHash = dto.PasswordHash,
                Email = dto.Email,
                Phone = dto.Phone,
                Role = dto.Role,
            };
            _context.Users.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<User> UpdateAsync(Guid id, UpdateUserDto dto)
        {
            var entity = await _context.Users.FindAsync(id);
            if (entity == null) return null;

            entity.Username = dto.Username;
            entity.PasswordHash = dto.PasswordHash;
            entity.Email = dto.Email;
            entity.Phone = dto.Phone;
            entity.Role = dto.Role;

            _context.Users.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Users.FindAsync(id);
            if (entity == null) return false;
            _context.Users.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
