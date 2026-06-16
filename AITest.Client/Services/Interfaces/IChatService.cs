using AITest.Client.DTOs;
using AITest.Client.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace AITest.Client.Services.Interfaces
{
    public interface IChatService
    {
        /// <summary>
        /// 使用发送账户检索消息列表
        /// </summary>
        /// <param name="peerAccount"></param>
        /// <returns></returns>
        Task<List<MessageModel>> GetMessageListAsync(string peerAccount);

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        Task<ResultDto> SendMessageAsync(MessageDto messageDto);
    }
}
