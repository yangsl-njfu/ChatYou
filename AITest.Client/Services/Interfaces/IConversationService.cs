using AITest.Client.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace AITest.Client.Services.Interfaces
{
    public interface IConversationService
    {
        /// <summary>
        /// 获取会话列表
        /// </summary>
        /// <returns></returns>
        Task<List<ConversationModel>> GetConversionList();
    }
}
