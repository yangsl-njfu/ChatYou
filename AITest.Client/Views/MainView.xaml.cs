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
    /// MainView.xaml 的交互逻辑
    /// </summary>
    public partial class MainView : Window
    {
        public MainView()
        {
            InitializeComponent();

            // 依赖注入获取 MainViewModel 实例并设置为 DataContext
            var vm = App.ServiceProvider.GetRequiredService<MainViewModel>();
            DataContext = vm;

            Loaded += (_, __) =>
            {
                if (vm.MenuItemList?.Count > 0)
                {
                    vm.SelectedMenuItem = vm.MenuItemList[0];
                }
            };
        }
    }
}
