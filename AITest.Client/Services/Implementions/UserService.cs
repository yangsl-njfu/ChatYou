using AITest.Client.DTOs;
using AITest.Client.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace AITest.Client.Services.Implements
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private string BaseUrl = "http://localhost:5141/api";

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<RegisterResultDto> RegisterAsync(string userName, string password)
        {
            try
            {
                //封装数据
                var registerData = new { UserName = userName, Password = password };
                //数据序列化
                var json = JsonSerializer.Serialize(registerData);
                //将数据包装为http格式
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                //发送数据
                var response = await _httpClient.PostAsync($"{BaseUrl}/user/register", content);
                //接受响应数据
                var responseJson = await response.Content.ReadAsStringAsync();
                //判断响应数据是否正常
                if (response.IsSuccessStatusCode)
                {
                    // 6. 把返回的 JSON 转成对象
                    return JsonSerializer.Deserialize<RegisterResultDto>(responseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return new RegisterResultDto
                {
                    Success = false,
                    Message = "注册失败"
                };
            }
            catch (Exception ex)
            {
                return new RegisterResultDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }

        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="account"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<LoginResultDto> LoginAsync(string account, string password)
        {
            var LaoginData = new {Account = account, Password = password }; 
            var json = JsonSerializer.Serialize(LaoginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BaseUrl}/login", content);
            var responseData = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return JsonSerializer.Deserialize<LoginResultDto>(responseData, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            return new LoginResultDto
            {
                Success = false,
                Message = "登录失败"
            };
        }
    }
}
