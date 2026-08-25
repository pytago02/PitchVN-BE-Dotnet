using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.DTOs.MasterData;
using pitch_vn_be_dotnet.Models.MasterData;

namespace pitch_vn_be_dotnet.Services.MasterDataService
{
    public interface IMasterDataService<TEntity> where TEntity : BaseMasterData
    {
        Task<IEnumerable<TEntity>> GetAllAsync(bool includeInactive = false);
        Task<TEntity?> GetByIdAsync(Guid id);
        Task<TEntity> CreateAsync(MasterDataDto dto);
        Task<TEntity?> UpdateAsync(Guid id, MasterDataDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
