using AITest.Client.Models;
using AITest.Client.Services.Interfaces;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace AITest.Client.Services.Implementions
{
    public class ConversationService : IConversationService
    {
        private readonly HttpClient _httpClient;
        private readonly string BaseUri = "http://localhost:5141/api/conversation";
        private IConversationService _conversationService;

        public ConversationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// 获取会话列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConversationModel>> GetConversionList()
        {
            var response = await _httpClient.GetAsync($"{BaseUri}/getConversationList");
            var responseJson = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var conversationList = JsonSerializer.Deserialize<List<ConversationModel>>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return conversationList;
            }

            //获取失败返回空列表
            return new List<ConversationModel>();
        }
    }
}
