using AITest.Client.Commands;
using AITest.Client.Services.Implementions;
using AITest.Client.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Packaging;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace AITest.Client.ViewModels
{
    class LoginViewModel : INotifyPropertyChanged
    {
        /**
         * 程序启动--》LoginView初始化--》LoginViewModel初始化--》Command初始化--》LoginView订阅
         * --》LoginView点击触发Command--》Command执行方法--》LoginViewModel发布--》LoginView
         * --》执行跳转界面
         */
        //跳转到注册页面
        public ICommand NavigateToRegisterCommand { get; }
        //跳转到主页面
        public ICommand NavigateToMainCommand { get; }
        //错误信息
        public string _ErrorMessage;
        //跳转到注册页面事件
        public event EventHandler OnNavigateToRegister;
        //跳转到主页面事件
        public event EventHandler OnNavigateToMain;
        public event PropertyChangedEventHandler? PropertyChanged;

        private IUserService _userService;

        public LoginViewModel(IUserService userService)
        {
            NavigateToRegisterCommand = new RelayCommand(ExecuteNavigateToRegister);
            NavigateToMainCommand = new AsyncRelayCommand(ExecuteNavigateToMain);
            _userService = userService;
        }

        //账号绑定
        private string _Account;
        public string Account
        {
            get { return _Account; }
            set
            {
                _Account = value;
                OnPropertyChanged();
            }
        }

        //密码绑定
        private string _Password;
        public string Password
        {
            get => _Password;
            set
            {
                _Password = value;  
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 数据变更通知
        /// </summary>
        /// <param name="propertyName"></param>
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 跳转到注册页面
        /// 发布
        /// </summary>
        private void ExecuteNavigateToRegister()
        {
            OnNavigateToRegister?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// 错误信息绑定
        /// </summary>
        public string ErrorMessage
        {
            get => _ErrorMessage;
            set
            {
                _ErrorMessage = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 跳转到主页面
        /// 发布
        /// </summary>
        private async Task ExecuteNavigateToMain()
        {
            if (string.IsNullOrEmpty(Account) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "账号和密码不能为空";
                return;
            }

            var result = await _userService.LoginAsync(Account, Password);
            if (!result.Success)
            {
                ErrorMessage = result.Message;
                return;
            }

            //登录成功，发布跳转到主页面事件
            SessionService.CurrentUserAccount = Account; // 存储当前登录的账号
            OnNavigateToMain?.Invoke(this, EventArgs.Empty);
        }
    }
}
