using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.DTOs.MasterData;
using pitch_vn_be_dotnet.Models.MasterData;

namespace pitch_vn_be_dotnet.Services.MasterDataService
{
    public class MasterDataService<TEntity> : IMasterDataService<TEntity> where TEntity : BaseMasterData, new()
    {
        private readonly AppDbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public MasterDataService(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool includeInactive = false)
        {
            var query = _dbSet.AsQueryable();
            if (!includeInactive)
            {
                query = query.Where(e => e.IsActive);
            }
            return await query.OrderBy(e => e.SortOrder).ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<TEntity> CreateAsync(MasterDataDto dto)
        {
            var entity = new TEntity
            {
                Code = dto.Code,
                Name = dto.Name,
                Description = dto.Description,
                SortOrder = dto.SortOrder,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _dbSet.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TEntity?> UpdateAsync(Guid id, MasterDataDto dto)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null) return null;

            entity.Code = dto.Code;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
