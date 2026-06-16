using AITest.Client.DTOs;
using AITest.Client.Models;
using AITest.Client.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace AITest.Client.Services.Implementions
{
    public class ChatService : IChatService
    {
        private readonly HttpClient _httpClient;
        private string BaseUri = "http://localhost:5141/api";

        public ChatService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// 使用PeerAccount获取与该账户的消息列表
        /// </summary>
        /// <param name="peerAccount"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<MessageModel>> GetMessageListAsync(string peerAccount)
        {
            var response = await _httpClient.GetAsync($"{BaseUri}/chat/getMesageList?" +
                $"peerAccount={peerAccount}");
            var responseJson = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                var messageList = JsonSerializer.Deserialize<List<MessageModel>>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return messageList;
            }

            //失败返回空列表
            return new List<MessageModel>();
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="messageDto"></param>
        /// <returns></returns>
        public async Task<ResultDto> SendMessageAsync(MessageDto messageDto)
        {
            var json = JsonSerializer.Serialize(messageDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BaseUri}/chat/sendMessage", content);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var resultDto = JsonSerializer.Deserialize<ResultDto>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return resultDto;
            }

            return new ResultDto
            {
                IsSuccess = false,
                Message = $"发送消息失败: {responseJson}"
            };
        }
    }
}
