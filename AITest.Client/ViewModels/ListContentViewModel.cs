using AITest.Client.DTOs;
using AITest.Client.Models;
using AITest.Client.Services.Implementions;
using AITest.Client.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;

namespace AITest.Client.ViewModels
{
    public class ListContentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        //会话列表
        private ObservableCollection<ConversationModel> _ConversitionList;
        //选中项
        private Object _SelectedItem;
        //利用委托实现viewmodel之间的通信，选中项改变时触发事件，通知DetailContentViewModel更新显示内容
        public event Action<ConversationModel> ConservationAction;
        private IConversationService _conversationService;

        private DetailContentViewModel _detailVm;

        public ListContentViewModel(IConversationService conversationService)
        {
            _conversationService = conversationService;
            _ConversitionList = new ObservableCollection<ConversationModel>();
        }

        // 由DI在构建时注入，确保和DetailContent区域使用的是同一个实例
        public void SetDetailViewModel(DetailContentViewModel detailVm)
        {
            _detailVm = detailVm;
            ConservationAction += _detailVm.HandleConversationSelected;
        }

        /// <summary>
        /// 获取会话列表数据，异步调用服务层方法获取数据并返回给View进行绑定显示
        /// </summary>
        /// <returns></returns>
        public async Task GetConversatoinList()
        {
            var conservationList = await _conversationService.GetConversionList();
            ConversitionList = new ObservableCollection<ConversationModel>(conservationList);
            SelectedItem = ConversitionList.Count > 0 ? ConversitionList[0] : null;
        }

        /// <summary>
        /// 绑定会话列表
        /// </summary>
        public ObservableCollection<ConversationModel> ConversitionList
        {
            get => _ConversitionList;
            set
            {
                _ConversitionList = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 绑定选中项
        /// </summary>
        public Object SelectedItem
        {
            get => _SelectedItem;
            set
            {
                _SelectedItem = value;
                OnPropertyChanged();

                if (value != null)
                    this.ConservationAction?.Invoke((ConversationModel)value);
            }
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
