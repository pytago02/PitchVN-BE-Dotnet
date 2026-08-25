using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.PitchBooking;

namespace pitch_vn_be_dotnet.Services.PitchBookingService
{
    public interface IPitchBookingService
    {
        Task<IEnumerable<PitchBooking>> GetAllAsync();
        Task<PitchBooking> GetByIdAsync(Guid id);
        Task<PitchBooking> CreateAsync(CreatePitchBookingDto dto);
        Task<PitchBooking> UpdateAsync(Guid id, UpdatePitchBookingDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
