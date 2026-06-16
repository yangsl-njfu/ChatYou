using System;
using System.Collections.Generic;
using System.Text;

namespace AITest.Client.Models
{
    public class ConversationModel
    {
        //会话id
        public int Id { get; }
        //接收者账户 外键
        public string MyAccount { get; set; }
        //发送者账户 外键
        public string PeerAccount { get; set; }
        //会话标题
        public string Title { get; set; } 
        //会话头像
        public string Avatar { get; set; }  
        //最后一条消息预览
        public string LastMessagePreview { get; set; }
        //最后一条消息时间
        public DateTime LastMessageTime { get; set; }
    }
}
