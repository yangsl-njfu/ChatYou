using AITest.Server.Data;
using Microsoft.AspNetCore.Mvc;
using AITest.Server.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using AITest.Server.DTOs;

namespace AITest.Server.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ChatController
    {
        private readonly AppDbContext _dbContext;

        public ChatController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 获取与指定账号的消息列表
        /// </summary>
        /// <param name="peerAccount"></param>
        /// <returns></returns>
        [HttpGet("getMesageList")]
        public async Task<List<Message>> GetMessageListByPeerAccount([FromQuery] string peerAccount)
        {
            var list = await _dbContext.Messages.Where(m => m.PeerAccount == peerAccount).ToListAsync();
            return list;
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="messageDto"></param>
        /// <returns></returns>
        [HttpPost("sendMessage")]
        public async Task<ResultDto> SendMessageAsync([FromBody] MessageDto messageDto)
        {
            try
            {
                var message = new Message
                {
                    PeerAccount = messageDto.PeerAccount,
                    Content = messageDto.Content,
                    SenderAccount = messageDto.SenderAccount,
                    SenderDateTime = DateTime.UtcNow
                };
                _dbContext.Messages.Add(message);
                await _dbContext.SaveChangesAsync();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "消息发送成功"
                };
            }
            catch (Exception ex)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = $"消息发送失败: {ex.Message}"
                };
            }
        }
    }
}
