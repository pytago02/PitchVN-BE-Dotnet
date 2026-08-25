using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.ChatMessage;

namespace pitch_vn_be_dotnet.Services.ChatMessageService
{
    public class ChatMessageService : IChatMessageService
    {
        private readonly AppDbContext _context;

        public ChatMessageService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ChatMessage>> GetAllAsync()
        {
            return await _context.ChatMessages.ToListAsync();
        }

        public async Task<ChatMessage> GetByIdAsync(Guid id)
        {
            return await _context.ChatMessages.FindAsync(id);
        }

        public async Task<ChatMessage> CreateAsync(CreateChatMessageDto dto)
        {
            var entity = new ChatMessage
            {
                ConversationId = dto.ConversationId,
                SenderId = dto.SenderId,
                SenderType = dto.SenderType,
                Text = dto.Text,
            };
            _context.ChatMessages.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<ChatMessage> UpdateAsync(Guid id, UpdateChatMessageDto dto)
        {
            var entity = await _context.ChatMessages.FindAsync(id);
            if (entity == null) return null;

            entity.ConversationId = dto.ConversationId;
            entity.SenderId = dto.SenderId;
            entity.SenderType = dto.SenderType;
            entity.Text = dto.Text;

            _context.ChatMessages.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.ChatMessages.FindAsync(id);
            if (entity == null) return false;
            _context.ChatMessages.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
