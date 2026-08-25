using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.ChatMessage;

namespace pitch_vn_be_dotnet.Services.ChatMessageService
{
    public interface IChatMessageService
    {
        Task<IEnumerable<ChatMessage>> GetAllAsync();
        Task<ChatMessage> GetByIdAsync(Guid id);
        Task<ChatMessage> CreateAsync(CreateChatMessageDto dto);
        Task<ChatMessage> UpdateAsync(Guid id, UpdateChatMessageDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
