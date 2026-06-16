using AITest.Client.Services.Implementions;
using AITest.Client.Services.Implements;
using AITest.Client.Services.Interfaces;
using AITest.Client.ViewModels;
using AITest.Client.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Windows;
using System.Windows.Navigation;

namespace AITest.Client
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //容器，全局可用
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //创建服务集合
            var services = new ServiceCollection();
            //注册服务
            ConfigureServices(services);
            //构建容器
            ServiceProvider = services.BuildServiceProvider();
            //从容器获取登录窗口并显示
            var loginView = ServiceProvider.GetService<MainView>();
            loginView.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            //注册HttpClient
            services.AddSingleton<HttpClient>();
            //注册服务 接口
            services.AddSingleton<IUserService,UserService>();
            services.AddSingleton<IChatService,ChatService>();
            services.AddSingleton<IConversationService, ConversationService>();
            services.AddSingleton<INavigateService, NavigateService>();
            //注册ViewModel
            services.AddTransient<RegisterViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<MainViewModel>();
            services.AddTransient<ListContentViewModel>();
            services.AddTransient<DetailContentViewModel>();
            //注册View
            services.AddTransient<RegisterView>();
            services.AddTransient<LoginView>();
            services.AddTransient<MainView>();
            services.AddTransient<ListContentView>();
            services.AddTransient<DetailContentView>();
        }
    }

}
