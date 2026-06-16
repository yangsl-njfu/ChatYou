using System;
using System.Collections.Generic;
using System.Text;

namespace AITest.Client.DTOs
{
    public class RegisterResultDto
    {
        public bool Success { get; set;  }
        public string Message { get; set; }
        public string Token { get; set; }
        public UserInfoDto User { get; set; }
    }
}
