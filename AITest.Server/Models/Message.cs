using System;
using System.Collections.Generic;
using System.Text;

namespace AITest.Server.Models
{
    public class Message
    {
        //消息id
        public int Id { get; set; }
        //发送者账户 外键
        public string SenderAccount { get; set; }
        //接收者账户 外键
        public string PeerAccount { get; set; } 
        //消息内容 
        public string Content { get; set; }
        //发送时间
        public DateTime SenderDateTime { get; set; }

        //是否是自己发送的消息
        public bool IsFromMe {  get; set; }
    }
}
