using AITest.Client.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using AITest.Client.Models;
using System.Windows.Input;
using AITest.Client.Commands;
using System.Windows;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Security.RightsManagement;
using System.Collections.ObjectModel;
using AITest.Client.Services.Interfaces;

namespace AITest.Client.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<MenuItem> _MenuItemList { get; set; }
        public MenuItem _SelectedMenuItem { get; set; }
        private object _ListContent;
        private object _DetailContent;
        public ICommand SelectioinMenuItemCommand { get; }
        public event PropertyChangedEventHandler? PropertyChanged;
        public Func<Task> isCheckedMessage;
        private INavigateService _navigateService;

        public MainViewModel(INavigateService navigateService)
        {
            SelectioinMenuItemCommand = new RelayCommand(OnMenuSelected);
            _MenuItemList = new ObservableCollection<MenuItem>
            {
                new MenuItem{ImageUrl = "/Resources/Message.png", Name = "消息" },
                new MenuItem{ImageUrl = "/Resources/people.png", Name = "联系人"}
            };
            _navigateService = navigateService;

            // default page selection should be triggered after composition (e.g., in view Loaded)
            // SelectedMenuItem = _MenuItemList[0];
            // OnMenuSelected();
        }

        /// <summary>
        /// 菜单数据绑定
        /// </summary>
        public ObservableCollection<MenuItem> MenuItemList
        {
            get => _MenuItemList;
            set
            {
                _MenuItemList = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中菜单数据绑定
        /// </summary>
        public MenuItem SelectedMenuItem
        {
            get => _SelectedMenuItem;
            set
            {
                _SelectedMenuItem = value;
                OnPropertyChanged();

                // trigger navigation when selection changes
                OnMenuSelected();
            }
        }

        /// <summary>
        /// 绑定列表内容
        /// </summary>
        public object ListContent
        {
            get => _ListContent;
            set
            {
                _ListContent = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 绑定详情内容
        /// </summary>
        public object DetailContent
        {
            get => _DetailContent;
            set
            {
                _DetailContent = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选择事件
        /// </summary>
        private void OnMenuSelected()
        {
            if (SelectedMenuItem == null) return;

            _navigateService.NavigateToList(SelectedMenuItem.Name);
            ListContent = _navigateService.ListContent;
            DetailContent = _navigateService.DetailContent;

            if (SelectedMenuItem.Name == "消息")
            {
                if (ListContent is ListContentViewModel listVm)
                {
                    _ = listVm.GetConversatoinList();   
                }
            }
        }

        /// <summary>
        /// 更新属性值时通知UI更新
        /// </summary>
        /// <param name="propertyName"></param>
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
