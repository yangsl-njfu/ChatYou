using AITest.Client.Models;
using AITest.Server.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;

namespace AITest.Server.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ConversationController
    {
        private readonly AppDbContext _dbContext;

        public ConversationController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 查询会话列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("getConversationList")]
        public async Task<List<Conversation>> GetConversationListAsync()
        {
            var conversationList = await _dbContext.Conversations.ToListAsync();
            return conversationList;
        }
    }
}
