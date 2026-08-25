using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PitchBooking;

namespace pitch_vn_be_dotnet.Services.PitchBookingService
{
    public class PitchBookingService : IPitchBookingService
    {
        private readonly AppDbContext _context;

        public PitchBookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PitchBooking>> GetAllAsync()
        {
            return await _context.PitchBookings.ToListAsync();
        }

        public async Task<PitchBooking> GetByIdAsync(Guid id)
        {
            return await _context.PitchBookings.FindAsync(id);
        }

        public async Task<PitchBooking> CreateAsync(CreatePitchBookingDto dto)
        {
            var entity = new PitchBooking
            {
                BookingCode = dto.BookingCode,
                PitchId = dto.PitchId,
                SubPitchId = dto.SubPitchId,
                TimeSlotId = dto.TimeSlotId,
                UserId = dto.UserId,
                UserName = dto.UserName,
                UserPhone = dto.UserPhone,
                UserNote = dto.UserNote,
                TotalPrice = dto.TotalPrice,
                PaymentMethodId = dto.PaymentMethodId,
                PaymentStatus = dto.PaymentStatus,
            };
            _context.PitchBookings.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<PitchBooking> UpdateAsync(Guid id, UpdatePitchBookingDto dto)
        {
            var entity = await _context.PitchBookings.FindAsync(id);
            if (entity == null) return null;

            entity.BookingCode = dto.BookingCode;
            entity.PitchId = dto.PitchId;
            entity.SubPitchId = dto.SubPitchId;
            entity.TimeSlotId = dto.TimeSlotId;
            entity.UserId = dto.UserId;
            entity.UserName = dto.UserName;
            entity.UserPhone = dto.UserPhone;
            entity.UserNote = dto.UserNote;
            entity.TotalPrice = dto.TotalPrice;
            entity.PaymentMethodId = dto.PaymentMethodId;
            entity.PaymentStatus = dto.PaymentStatus;

            _context.PitchBookings.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.PitchBookings.FindAsync(id);
            if (entity == null) return false;
            _context.PitchBookings.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}


