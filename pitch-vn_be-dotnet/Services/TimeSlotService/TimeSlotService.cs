using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TimeSlot;

namespace pitch_vn_be_dotnet.Services.TimeSlotService
{
    public class TimeSlotService : ITimeSlotService
    {
        private readonly AppDbContext _context;

        public TimeSlotService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TimeSlot>> GetAllAsync()
        {
            return await _context.TimeSlots.ToListAsync();
        }

        public async Task<TimeSlot> GetByIdAsync(Guid id)
        {
            return await _context.TimeSlots.FindAsync(id);
        }

        public async Task<TimeSlot> CreateAsync(CreateTimeSlotDto dto)
        {
            var entity = new TimeSlot
            {
                SubPitchId = dto.SubPitchId,
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Price = dto.Price,
                IsGoldenHour = dto.IsGoldenHour,
                Status = dto.Status,
            };
            _context.TimeSlots.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TimeSlot> UpdateAsync(Guid id, UpdateTimeSlotDto dto)
        {
            var entity = await _context.TimeSlots.FindAsync(id);
            if (entity == null) return null;

            entity.SubPitchId = dto.SubPitchId;
            entity.Date = dto.Date;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.Price = dto.Price;
            entity.IsGoldenHour = dto.IsGoldenHour;
            entity.Status = dto.Status;

            _context.TimeSlots.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.TimeSlots.FindAsync(id);
            if (entity == null) return false;
            _context.TimeSlots.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
