using AITest.Client.Commands;
using AITest.Client.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace AITest.Client.ViewModels
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        //跳转命令
        public ICommand NavigateToLoginCommand { get; }
        //注册命令
        public ICommand RegisterCommand { get; }
        public event EventHandler NavigateToLoginEvent;
        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly IUserService _userService;
        
        public RegisterViewModel(IUserService userService)
        {
            this._userService = userService;
            RegisterCommand = new AsyncRelayCommand(ExecuteRegisterAsync);
            NavigateToLoginCommand = new RelayCommand(ExecuteNavigateToLogin);
        }

        //发布
        private void ExecuteNavigateToLogin()
        {
            NavigateToLoginEvent?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// 执行注册
        /// </summary>
        /// <returns></returns>
        private async Task ExecuteRegisterAsync()
        {
            //检查字段是否为空
            if (string.IsNullOrEmpty(this._account)
                || string.IsNullOrEmpty(this._password)
                || string.IsNullOrEmpty(this._confirmPassword))
            {
                ErrorMessage = "请填写所有信息";
                return;
            }

            //检查密码和确认密码是否一致
            if (this._password != this._confirmPassword)
            {
                ErrorMessage = "密码和确认密码不一致";
                return;
            }

            var result = await _userService.RegisterAsync(this._account, this._confirmPassword);
            if (result.Success)
            {
                NavigateToLoginEvent?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                ErrorMessage = "注册失败";
                return;
            }
        }

        /// <summary>
        /// 错误信息提示
        /// </summary>
        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        //账号
        private string _account;
        public string Account
        {
            get => _account;
            set
            {
                _account = value;
                OnPropertyChanged();
            }
        }

        //密码
        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        //确认密码
        private string _confirmPassword;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 触发属性通知
        /// CallerMemberName自动获取属性名 也可以使用string进行传参
        /// </summary>
        /// <param name="propertyName"></param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyName));
        }
    }
}
