using AITest.Client.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AITest.Client.Views
{
    /// <summary>
    /// LoginViews.xaml 的交互逻辑
    /// </summary>
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();

            var vm = App.ServiceProvider.GetRequiredService<LoginViewModel>();
            vm.OnNavigateToRegister += OnNivagateToRegister;
            vm.OnNavigateToMain += OnNavigateToMain;
            DataContext = vm;
        }

        /// <summary>
        /// 跳转到注册页面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnNivagateToRegister(object sender, EventArgs e)
        {
            var registerView = new RegisterView();
            registerView.Show();
            this.Close();
        }

        /// <summary>
        /// 跳转到主页面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnNavigateToMain(object sender, EventArgs e)
        {
            var mainView = new MainView();
            mainView.Show();
            this.Close();
        }
    }
}
