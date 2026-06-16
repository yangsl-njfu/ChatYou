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
    /// RegisterView.xaml 的交互逻辑
    /// </summary>
    public partial class RegisterView : Window
    {
        public RegisterView()
        {
            InitializeComponent();

            //从容器中取出注册的viewModel
            var vm = App.ServiceProvider.GetRequiredService<RegisterViewModel>();
            vm.NavigateToLoginEvent += NavigateToLogin;

            DataContext = vm;
        }

        private void NavigateToLogin(object sender, EventArgs e)
        {
            var view = new LoginView();
            view.Show();    
            this.Close();
        }
    }
}
