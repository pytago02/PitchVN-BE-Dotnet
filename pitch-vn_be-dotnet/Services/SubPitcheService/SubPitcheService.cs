using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.SubPitche;

namespace pitch_vn_be_dotnet.Services.SubPitcheService
{
    public class SubPitcheService : ISubPitcheService
    {
        private readonly AppDbContext _context;

        public SubPitcheService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubPitche>> GetAllAsync()
        {
            return await _context.SubPitches.ToListAsync();
        }

        public async Task<SubPitche> GetByIdAsync(Guid id)
        {
            return await _context.SubPitches.FindAsync(id);
        }

        public async Task<SubPitche> CreateAsync(CreateSubPitcheDto dto)
        {
            var entity = new SubPitche
            {
                PitchId = dto.PitchId,
                Name = dto.Name,
                PitchTypeId = dto.PitchTypeId ?? Guid.Empty,
                Surface = dto.Surface,
                BasePrice = dto.BasePrice,
                HasCover = dto.HasCover,
            };
            _context.SubPitches.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<SubPitche> UpdateAsync(Guid id, UpdateSubPitcheDto dto)
        {
            var entity = await _context.SubPitches.FindAsync(id);
            if (entity == null) return null;

            entity.PitchId = dto.PitchId;
            entity.Name = dto.Name;
// entity.PitchTypeId = dto.PitchTypeId ?? Guid.Empty;
            entity.Surface = dto.Surface;
            entity.BasePrice = dto.BasePrice;
            entity.HasCover = dto.HasCover;

            _context.SubPitches.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.SubPitches.FindAsync(id);
            if (entity == null) return false;
            _context.SubPitches.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}




