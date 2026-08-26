using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Pitche;

namespace pitch_vn_be_dotnet.Services.PitcheService
{
    public class PitcheService : IPitcheService
    {
        private readonly AppDbContext _context;

        public PitcheService(AppDbContext context)
        {
            _context = context;
        }

        private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var r = 6371; // Radius of the earth in km
            var dLat = Deg2Rad(lat2 - lat1);
            var dLon = Deg2Rad(lon2 - lon1);
            var a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(Deg2Rad(lat1)) * Math.Cos(Deg2Rad(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            var d = r * c; // Distance in km
            return d;
        }

        private static double Deg2Rad(double deg)
        {
            return deg * (Math.PI / 180);
        }

        public async Task<IEnumerable<Pitche>> GetAllAsync()
        {
            return await _context.Pitches.ToListAsync();
        }

        public async Task<IEnumerable<Pitche>> SearchAsync(SearchPitcheDto dto)
        {
            var query = _context.Pitches.AsQueryable();
            var requestedFacilityIds = new List<Guid>();

            if (!string.IsNullOrEmpty(dto.City))
                query = query.Where(p => p.City != null && p.City.ToLower().Contains(dto.City.ToLower()));

            if (!string.IsNullOrEmpty(dto.District))
                query = query.Where(p => p.District != null && p.District.ToLower().Contains(dto.District.ToLower()));

            if (!string.IsNullOrEmpty(dto.Ward))
                query = query.Where(p => p.Address != null && p.Address.ToLower().Contains(dto.Ward.ToLower()));

            if (!string.IsNullOrEmpty(dto.Facilities))
            {
                requestedFacilityIds = dto.Facilities
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(value => Guid.TryParse(value.Trim(), out var id) ? id : Guid.Empty)
                    .Where(id => id != Guid.Empty)
                    .ToList();
            }

            if (dto.Date.HasValue)
            {
                var targetDate = dto.Date.Value.Date;
                var timeSlotQuery = _context.TimeSlots.Where(ts => ts.Date.HasValue && ts.Date.Value.Date == targetDate && ts.Status == "available" && ts.IsDeleted != true);

                if (dto.StartTime.HasValue)
                {
                    timeSlotQuery = timeSlotQuery.Where(ts => ts.StartTime.HasValue && ts.StartTime.Value.TimeOfDay >= dto.StartTime.Value);
                }
                
                if (dto.EndTime.HasValue)
                {
                    timeSlotQuery = timeSlotQuery.Where(ts => ts.EndTime.HasValue && ts.EndTime.Value.TimeOfDay <= dto.EndTime.Value);
                }

                var availablePitchIds = await timeSlotQuery
                    .Join(_context.SubPitches, ts => ts.SubPitchId, sp => sp.Id, (ts, sp) => sp.PitchId)
                    .Distinct()
                    .ToListAsync();

                query = query.Where(p => availablePitchIds.Contains(p.Id));
            }

            var results = await query.ToListAsync();

            if (requestedFacilityIds.Count > 0)
            {
                results = results
                    .Where(p => requestedFacilityIds.All(id => p.Facilities.Contains(id)))
                    .ToList();
            }

            if (dto.Lat.HasValue && dto.Lng.HasValue && dto.Radius.HasValue)
            {
                results = results.Where(p => p.Lat.HasValue && p.Lng.HasValue && 
                    CalculateDistance(dto.Lat.Value, dto.Lng.Value, p.Lat.Value, p.Lng.Value) <= dto.Radius.Value).ToList();
            }

            return results;
        }

        public async Task<Pitche> GetByIdAsync(Guid id)
        {
            return await _context.Pitches.FindAsync(id);
        }

        public async Task<Pitche> CreateAsync(CreatePitcheDto dto)
        {
            var entity = new Pitche
            {
                OwnerId = dto.OwnerId,
                Name = dto.Name,
                Address = dto.Address,
                District = dto.District,
                City = dto.City,
                Lat = dto.Lat,
                Lng = dto.Lng,
                Phone = dto.Phone,
                CoverImage = dto.CoverImage,
                Images = dto.Images,
                Description = dto.Description,
                OpenHours = dto.OpenHours,
                Facilities = dto.Facilities ?? new List<Guid>(),
                Rating = dto.Rating,
                ReviewCount = dto.ReviewCount,
                MinPrice = dto.MinPrice,
                MaxPrice = dto.MaxPrice,
            };
            _context.Pitches.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Pitche> UpdateAsync(Guid id, UpdatePitcheDto dto)
        {
            var entity = await _context.Pitches.FindAsync(id);
            if (entity == null) return null;

            entity.OwnerId = dto.OwnerId;
            entity.Name = dto.Name;
            entity.Address = dto.Address;
            entity.District = dto.District;
            entity.City = dto.City;
            entity.Lat = dto.Lat;
            entity.Lng = dto.Lng;
            entity.Phone = dto.Phone;
            entity.CoverImage = dto.CoverImage;
            entity.Images = dto.Images;
            entity.Description = dto.Description;
            entity.OpenHours = dto.OpenHours;
            entity.Facilities = dto.Facilities ?? new List<Guid>();
            entity.Rating = dto.Rating;
            entity.ReviewCount = dto.ReviewCount;
            entity.MinPrice = dto.MinPrice;
            entity.MaxPrice = dto.MaxPrice;

            _context.Pitches.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Pitches.FindAsync(id);
            if (entity == null) return false;
            _context.Pitches.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
