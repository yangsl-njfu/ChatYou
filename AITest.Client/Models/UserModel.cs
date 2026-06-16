using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;

namespace AITest.Client.Models
{
    class UserModel
    {
        // 账号 主键
        public string Account { get; set; }
        // 密码
        public string Password { get; set; }
        // 昵称
        public string NickName { get; set; }
        // 头像
        public string Avatar { get; set; }
    }
}
