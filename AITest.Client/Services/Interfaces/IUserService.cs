using AITest.Client.DTOs;
using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Text;

namespace AITest.Client.Services.Interfaces
{
    public interface IUserService
    {
        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public Task<RegisterResultDto> RegisterAsync(string userName, string password);

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="account"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public Task<LoginResultDto> LoginAsync(string account, string password);
    }
}
