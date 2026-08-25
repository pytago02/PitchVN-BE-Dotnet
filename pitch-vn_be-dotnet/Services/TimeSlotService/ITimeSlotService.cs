using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.TimeSlot;

namespace pitch_vn_be_dotnet.Services.TimeSlotService
{
    public interface ITimeSlotService
    {
        Task<IEnumerable<TimeSlot>> GetAllAsync();
        Task<TimeSlot> GetByIdAsync(Guid id);
        Task<TimeSlot> CreateAsync(CreateTimeSlotDto dto);
        Task<TimeSlot> UpdateAsync(Guid id, UpdateTimeSlotDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
