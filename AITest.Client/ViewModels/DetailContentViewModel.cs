using AITest.Client.Commands;
using AITest.Client.DTOs;
using AITest.Client.Models;
using AITest.Client.Services.Implementions;
using AITest.Client.Services.Interfaces;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace AITest.Client.ViewModels
{
    public class DetailContentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private string _peerAccount;
        private ObservableCollection<MessageModel> _messageList;
        private string _InputContent;
        public ICommand _sendCommand;
        //注入ChatService
        private IChatService _chatService;

        public DetailContentViewModel(IChatService chatService)
        {
            _chatService = chatService;
            _messageList = new ObservableCollection<MessageModel>();
            _sendCommand = new AsyncRelayCommand(SendMessage);
        }

        /// <summary>
        /// 处理会话选择事件，获取对应会话的消息列表并更新 MessageList 属性
        /// </summary>
        /// <param name="conversation"></param>
        /// <returns></returns>
        public void HandleConversationSelected(ConversationModel conversation)
        {
            _ = GetMessageByPeerAccount(conversation);
        }

        /// <summary>
        /// 获取指定会话的消息列表，并更新绑定的 MessageList 属性
        /// </summary>
        /// <param name="conversation"></param>
        /// <returns></returns>
        private async Task GetMessageByPeerAccount(ConversationModel conversation)
        {
            PeerAccount = conversation.PeerAccount;

            var list = await _chatService.GetMessageListAsync(conversation.PeerAccount);
            MessageList = new ObservableCollection<MessageModel>(list);
        }

        /// <summary>
        /// 对方账号
        /// </summary>
        public string PeerAccount
        {
            get => _peerAccount;
            set
            {
                if (_peerAccount != value)
                {
                    _peerAccount = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 绑定消息列表
        /// </summary>
        public ObservableCollection<MessageModel> MessageList
        {
            get => _messageList;
            set
            {
                if (_messageList != value)
                {
                    _messageList = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 绑定输入框内容
        /// </summary>
        public string InputContent
        {
            get => _InputContent;
            set
            {
                if (_InputContent != value)
                {
                    _InputContent = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        private async Task SendMessage()
        {
            if (string.IsNullOrWhiteSpace(PeerAccount))
            {
                MessageBox.Show("请先选择一个会话", "提示",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return ;
            }

            if (string.IsNullOrWhiteSpace(InputContent))
            {
                MessageBox.Show("消息内容不能为空", "提示",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return ;
            }

            var res = await _chatService.SendMessageAsync(new MessageDto
            {
                Content = InputContent,
                SenderAccount = SessionService.CurrentUserAccount,
                SenderDateTime = DateTime.Now,
                IsFromMe = true
            });

            if (!res.IsSuccess)
            {
                MessageBox.Show($"消息发送失败: {res.Message}", "错误",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }

            InputContent = string.Empty;
            return ;
        }

        /// <summary>
        /// 绑定事件
        /// </summary>
        /// <param name="propertyName"></param>
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
