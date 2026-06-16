using System;
using System.Collections.Generic;
using System.Text;

namespace AITest.Client.Services.Implementions
{
    public static class SessionService
    {
        // 当前登录用户的账户 
        //TODO: 使用JWT
        public static string CurrentUserAccount { get; set; }
    }
}
