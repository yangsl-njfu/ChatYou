# WPF 数据绑定 — 从零到项目实战

> 基于 AITest 聊天应用项目，逐概念拆解数据绑定的每一步。

---

## 1. 基础概念

WPF 的数据绑定本质是一个**桥梁**：

```
ViewModel (C# 数据)  ←→  Binding  ←→  View (XAML 界面)
```

- **数据源**：ViewModel 的属性（如 Account、MessageList）
- **绑定目标**：XAML 控件的依赖属性（如 TextBox.Text、ListBox.ItemsSource）
- **方向**：TwoWay（双向）、OneWay（VM→View）、OneWayToSource（View→VM）

**核心原则**：界面不直接操作数据，数据驱动界面变化。

---

## 2. 第一步：ViewModel 实现 INotifyPropertyChanged

### 为什么需要这个接口？

当 C# 代码修改了属性值（比如 Account = "admin"），WPF 需要知道"这个属性变了，请更新界面"。这个"通知"机制就是 `INotifyPropertyChanged`。

### 项目中的完整实现

以 `RegisterViewModel.cs` 为例：

```csharp
public class RegisterViewModel : INotifyPropertyChanged
{
    // 声明事件（WPF 框架会订阅这个事件）
    public event PropertyChangedEventHandler? PropertyChanged;

    // 私有字段 + 公开属性（每个绑定属性都要这样写）
    private string _account;
    public string Account
    {
        get => _account;
        set
        {
            _account = value;
            OnPropertyChanged();   // 通知界面："Account 变了！"
        }
    }

    // 通知方法 CallerMemberName 自动填属性名，不用手写字符串
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
```

### 所有 ViewModel 都遵循这个模式

| ViewModel | 绑定的属性 |
|-----------|-----------|
| LoginViewModel | Account, Password, ErrorMessage |
| RegisterViewModel | Account, Password, ConfirmPassword, ErrorMessage |
| MainViewModel | MenuItemList, SelectedMenuItem, ListContent, DetailContent |
| ListContentViewModel | ConversitionList, SelectedItem |
| DetailContentViewModel | PeerAccount, MessageList, InputContent |

---

## 3. 第二步：View 的 code-behind 设置 DataContext

每个 WPF 控件都有 DataContext 属性，{Binding} 默认从这里找数据。

LoginView.xaml.cs：

```csharp
public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();

        var vm = App.ServiceProvider.GetRequiredService<LoginViewModel>();

        vm.OnNavigateToRegister += OnNavigateToRegister;
        vm.OnNavigateToMain += OnNavigateToMain;

        // ★ 关键：设置 DataContext
        DataContext = vm;
    }
}
```

### DataContext 查找机制

```
XAML: <TextBox Text="{Binding Account}" />

WPF 查找顺序：
  1. TextBox 自己的 DataContext（通常为 null）
  2. 父级 StackPanel（通常为 null）
  3. Window 的 DataContext → 找到 LoginViewModel
  4. 在 LoginViewModel 中找 "Account" 属性 → 绑定成功
```

只需在 Window 上设置一次 DataContext，内部所有控件都能用。

---

## 4. 第三步：XAML 中用 {Binding} 绑定属性

LoginView.xaml：

```xml
<!-- 默认 TwoWay：输入框改了，VM 也改 -->
<TextBox Text="{Binding Account}" Width="200" Height="20"/>

<!-- OneWay：只显示 -->
<TextBlock Text="{Binding ErrorMessage}" Foreground="Red"/>
```

### 绑定模式速查

| 模式 | 流向 | 典型场景 |
|------|------|---------|
| TwoWay | 双向 | TextBox、CheckBox |
| OneWay | VM → View | TextBlock、Label |
| OneWayToSource | View → VM | 极少用 |
| OneTime | 仅初始化 | 静态文本 |

---

## 5. 第四步：集合绑定 ItemsSource + DataTemplate

### MainView 左侧菜单栏

```xml
<ListBox ItemsSource="{Binding MenuItemList}"
         SelectedItem="{Binding SelectedMenuItem, Mode=TwoWay}">

    <ListBox.ItemTemplate>
        <DataTemplate>
            <StackPanel Orientation="Horizontal">
                <Image Source="{Binding ImageUrl}" Width="20" Height="20"/>
                <TextBlock Text="{Binding Name}" Margin="5,0,0,0"/>
            </StackPanel>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>
```

### ListContentView 会话列表

```xml
<ListBox ItemsSource="{Binding ConversitionList}"
         SelectedItem="{Binding SelectedItem}">
    <ListBox.ItemTemplate>
        <DataTemplate>
            <Grid>
                <!-- 头像 -->
                <Ellipse Grid.Column="0" Width="40" Height="40">
                    <Ellipse.Fill>
                        <ImageBrush ImageSource="{Binding Avatar}"/>
                    </Ellipse.Fill>
                </Ellipse>
                <!-- 名称 + 最后消息 -->
                <StackPanel Grid.Column="1" Orientation="Vertical">
                    <StackPanel Orientation="Horizontal">
                        <TextBlock Text="{Binding Title}" FontWeight="Bold"/>
                        <TextBlock Text="{Binding LastMessageTime}" Foreground="Gray"
                                   Margin="8,0,0,0"/>
                    </StackPanel>
                    <TextBlock Text="{Binding LastMessagePreview}"/>
                </StackPanel>
            </Grid>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>
```

### 为什么用 ObservableCollection？

```csharp
// 普通 List 不会通知界面更新
// ObservableCollection 增删改时自动通知 WPF 刷新
public ObservableCollection<ConversationModel> ConversitionList { get; set; }
```

---

## 6. 第五步：ContentControl + DataTemplate by Type

项目中**最优雅的设计**：根据 ViewModel 类型自动选择对应 View。

### 定义模板

MainView.xaml Window.Resources：

```xml
<Window.Resources>
    <DataTemplate DataType="{x:Type vm:ListContentViewModel}">
        <views:ListContentView/>
    </DataTemplate>
    <DataTemplate DataType="{x:Type vm:DetailContentViewModel}">
        <views:DetailContentView/>
    </DataTemplate>
</Window.Resources>
```

### 使用

```xml
<!-- Content 是哪种 ViewModel 类型 → 自动选对应 View -->
<ContentControl Grid.Column="1" Content="{Binding ListContent}"/>
<ContentControl Grid.Column="2" Content="{Binding DetailContent}"/>
```

### ViewModel 中赋值

```csharp
private void OnMenuSelected()
{
    _navigateService.NavigateToList(SelectedMenuItem.Name);
    ListContent = _navigateService.ListContent;    // ListContentViewModel
    DetailContent = _navigateService.DetailContent; // DetailContentViewModel
}
```

### 切换流程

```
点击菜单 → SelectedMenuItem 变化 → OnMenuSelected()
→ NavigateService 创建 ViewModel → 赋给 ListContent / DetailContent
→ OnPropertyChanged 通知 → ContentControl 检测类型
→ 匹配 DataTemplate → 渲染对应 UserControl
```

---

## 7. 第六步：DataTrigger 根据数据切换 UI

聊天详情中区分"自己发的"和"对方发的"消息。

DetailContentView.xaml：

```xml
<DataTemplate>
    <Grid>
        <!-- 好友消息 默认隐藏 -->
        <StackPanel x:Name="LeftMsg" Grid.Column="0"
                    HorizontalAlignment="Left" Visibility="Collapsed">
            <TextBlock Text="{Binding SenderAccount}" FontWeight="Bold"/>
            <TextBlock Text="{Binding Content}" TextWrapping="Wrap"/>
        </StackPanel>

        <!-- 我的消息 默认隐藏 -->
        <StackPanel x:Name="RightMsg" Grid.Column="2"
                    HorizontalAlignment="Right" Visibility="Collapsed">
            <TextBlock Text="{Binding SenderAccount}" FontWeight="Bold"/>
            <TextBlock Text="{Binding Content}" TextWrapping="Wrap"/>
        </StackPanel>
    </Grid>

    <!-- DataTrigger 根据 IsFromMe 切换显示 -->
    <DataTemplate.Triggers>
        <DataTrigger Binding="{Binding IsFromMe}" Value="True">
            <Setter TargetName="RightMsg" Property="Visibility" Value="Visible"/>
        </DataTrigger>
        <DataTrigger Binding="{Binding IsFromMe}" Value="False">
            <Setter TargetName="LeftMsg" Property="Visibility" Value="Visible"/>
        </DataTrigger>
    </DataTemplate.Triggers>
</DataTemplate>
```

纯 XAML 根据数据变化自动切换界面，不用写 C#。

---

## 8. 第七步：附加属性绑定 PasswordBox 特例

PasswordBox.Password 不是依赖属性，不能直接用 {Binding}。

### 解决方案：附加属性

PasswordBoxHelper.cs：

```csharp
public static class PasswordBoxHelper
{
    // 注册附加属性
    public static readonly DependencyProperty PasswordProperty =
        DependencyProperty.RegisterAttached(
            "Password",
            typeof(string),
            typeof(PasswordBoxHelper),
            new PropertyMetadata(string.Empty, OnPasswordPropertyChanged));

    // Get / Set
    public static string GetPassword(DependencyObject obj) => (string)obj.GetValue(PasswordProperty);
    public static void SetPassword(DependencyObject obj, string value) => obj.SetValue(PasswordProperty, value);

    // VM值变化 → 同步到 PasswordBox
    private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) { ... }

    // 用户输入 → 同步回 VM
    private static void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e) { ... }
}
```

### XAML 中使用

```xml
<PasswordBox helpers:PasswordBoxHelper.Password="{Binding Password}" .../>
```

---

## 9. 第八步：Command 绑定

### ViewModel 声明

```csharp
public ICommand RegisterCommand { get; }

public RegisterViewModel(IUserService userService)
{
    RegisterCommand = new AsyncRelayCommand(ExecuteRegisterAsync); // 异步
    NavigateToLoginCommand = new RelayCommand(ExecuteNavigateToLogin); // 同步
}
```

### XAML 绑定

```xml
<Button Command="{Binding RegisterCommand}" Content="注册"/>
<Hyperlink Command="{Binding NavigateToLoginCommand}">去登录</Hyperlink>
```

### Interaction.Triggers 绑定非按钮事件

```xml
<ListBox ...>
    <i:Interaction.Triggers>
        <i:EventTrigger EventName="SelectionChanged">
            <i:InvokeCommandAction Command="{Binding SelectioinMenuItemCommand}"/>
        </i:EventTrigger>
    </i:Interaction.Triggers>
</ListBox>
```

---

## 10. 完整数据流总览

```
┌──────────────────────────────────────────────┐
│              数据绑定完整链路                   │
├──────────────────────────────────────────────┤
│                                              │
│  View.xaml  ←─  DataContext=vm  ──  .cs     │
│  {Binding}                              │    │
│      │                                  │    │
│      │  WPF绑定引擎 根据属性名查找          │    │
│      ▼                                  │    │
│  ┌──────────────────────────────┐        │    │
│  │ ViewModel                    │        │    │
│  │ INotifyPropertyChanged       │        │    │
│  │                              │        │    │
│  │ private_field → public Prop  │        │    │
│  │ ObservableCollection<> List  │        │    │
│  │ ICommand Cmd                 │        │    │
│  │                              │        │    │
│  │ PropertyChanged?.Invoke()    │        │    │
│  │ "Account 变了，刷新界面！"     │        │    │
│  └──────────────┬───────────────┘        │    │
│                 │ 调用                     │    │
│                 ▼                         │    │
│  ┌──────────────────────┐                │    │
│  │  Service / API       │ HTTP请求后端     │    │
│  └──────────────────────┘                │    │
└──────────────────────────────────────────────┘
```

### 登录按钮完整交互

```
1. 用户输入账号 "admin"
   → TextBox.Text 变化 → TwoWay → ViewModel.Account = "admin"

2. 用户输入密码 → ViewModel.Password = "123456"

3. 用户点击"登录"
   → Command="{Binding NavigateToMainCommand}"
   → AsyncRelayCommand.Execute()
   → 执行 ExecuteNavigateToMain()
   → 调用 _userService.LoginAsync("admin", "123456")
   → API 返回成功

4. ViewModel 发布事件: OnNavigateToMain?.Invoke(...)

5. LoginView 收到事件:
   → new MainView().Show() → this.Close()
```

---

## 关键要点总结

| 概念 | 作用 | 项目位置 |
|------|------|---------|
| INotifyPropertyChanged | 数据变了通知界面 | 所有 ViewModel |
| DataContext | XAML 绑定的数据源 | 各 View.xaml.cs |
| {Binding} | XAML 声明绑定 | 所有 .xaml |
| ItemsSource + DataTemplate | 列表 + 自定义样式 | ListBox |
| ContentControl + DataTemplate by Type | 按 ViewModel 类型自动换 View | MainView.xaml |
| DataTrigger | 按数据值切换样式 | DetailContentView（左右消息） |
| 附加属性 | 让 PasswordBox 能绑定 | PasswordBoxHelper.cs |
| ICommand | 按钮绑定到方法 | RelayCommand / AsyncRelayCommand |
| ObservableCollection | 集合变化通知界面 | 所有列表数据 |
---

# 附：Prism 框架改写对照

> 不修改代码，纯讲解：当前项目的手动 MVVM 如何切换为 Prism 框架写法。

## 快速对比：做了什么？

| 角色 | 当前（手动 MVVM） | Prism 替你做 |
|------|------------------|-------------|
| 命令 | 手写 RelayCommand / AsyncRelayCommand | 内置 DelegateCommand |
| 属性通知 | 手写 INotifyPropertyChanged + OnPropertyChanged() | 继承 BindableBase，调 SetProperty() |
| 依赖注入 | App.xaml.cs 手写 ServiceCollection | 覆写 RegisterTypes，一行搞定 |
| 页面导航 | 自定义 NavigateService + 事件 | RegionManager.RequestNavigate |
| View-ViewModel 绑定 | 手动 DataContext = vm | ViewModelLocator 自动绑定 |
| ViewModel 间通信 | C# event / Action 委托 | EventAggregator 发布-订阅 |
| 窗口/弹窗 | new Window().Show() | IDialogService |

---

## 1. 命令：RelayCommand → DelegateCommand

**你现在写的（手写 ICommand 实现）：**

```csharp
// RelayCommand.cs — 手写 ICommand，30+ 行
internal class RelayCommand : ICommand
{
    private readonly Action _execute;
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute();
}

// AsyncRelayCommand.cs — 手写异步 + 防重入，50+ 行
public class AsyncRelayCommand : ICommand
{
    private bool _isExecuting;
    public bool CanExecute(object? parameter) => !_isExecuting;
    public async void Execute(object? parameter) { ... try/finally ... }
}
```

**Prism 内置，不用自己写：**

```csharp
using Prism.Commands;

public class LoginViewModel : BindableBase
{
    public DelegateCommand NavigateToRegisterCommand { get; }
    public DelegateCommand NavigateToMainCommand { get; }

    public LoginViewModel()
    {
        NavigateToRegisterCommand = new DelegateCommand(ExecuteNavigateToRegister);
        // async 命令直接用 async void lambda
        NavigateToMainCommand = new DelegateCommand(async () => await ExecuteNavigateToMain());
    }
}
```

`RelayCommand.cs` 和 `AsyncRelayCommand.cs` 可以删掉。

---

## 2. 属性通知：手动 INotifyPropertyChanged → BindableBase

**你现在写的（每个 ViewModel 都要复制模板代码）：**

```csharp
public class LoginViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _Account;
    public string Account
    {
        get => _Account;
        set { _Account = value; OnPropertyChanged(); }
    }

    // 每个 VM 复制这段
    private void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
```

**Prism 写法：**

```csharp
public class LoginViewModel : BindableBase   // 继承一个类
{
    private string _account;
    public string Account
    {
        get => _account;
        set => SetProperty(ref _account, value);  // 一行替换 6 行，自带相等判断
    }
    // OnPropertyChanged 不需要了
}
```

---

## 3. 依赖注入：手写 ServiceCollection → PrismApplication

**你现在写的 App.xaml.cs：**

```csharp
public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();
        var loginView = ServiceProvider.GetService<MainView>();
        loginView.Show();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<IUserService, UserService>();
        services.AddTransient<LoginViewModel>();  // 每个 VM、View 都要手写
        services.AddTransient<LoginView>();
        // ... 每个都要
    }
}
```

**Prism 写法（App.xaml 改成 `<prism:PrismApplication>`）：**

```csharp
public partial class App : PrismApplication
{
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<IUserService, UserService>();
        // ViewModel 和 View 不需要手动注册，Prism 自动发现
    }

    protected override Window CreateShell()
    {
        return Container.Resolve<MainView>();
    }

    protected override void InitializeShell(Window shell)
    {
        base.InitializeShell(shell);
        shell.Show();
    }
}
```

不再需要 `public static IServiceProvider`，不再逐个注册 VM 和 View。

---

## 4. ViewModel 自动绑定：手动 DataContext → ViewModelLocator

**你现在每个 View 的 .xaml.cs 都要：**

```csharp
public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();
        var vm = App.ServiceProvider.GetRequiredService<LoginViewModel>();
        DataContext = vm;
    }
}
```

**Prism 完全不需要。** 只要命名遵守约定就行：

```
Views/LoginView    → 自动找并绑定 → ViewModels/LoginViewModel
Views/MainView     → 自动找并绑定 → ViewModels/MainViewModel
```

一行 code-behind 都不用写。

---

## 5. 页面导航：NavigateService → RegionManager（变化最大）

**你现在写的 NavigateService.cs：**

```csharp
public class NavigateService : INavigateService
{
    public object ListContent { get; set; }
    public object DetailContent { get; set; }

    public void NavigateToList(string pageName)
    {
        switch (pageName)
        {
            case "消息":
                var listVm = _sp.GetRequiredService<ListContentViewModel>();
                var detailVm = _sp.GetRequiredService<DetailContentViewModel>();
                ListContent = listVm;
                DetailContent = detailVm;
                break;
        }
    }
}
```

然后 MainView.xaml 用 ContentControl + DataTemplate by Type 渲染：

```xml
<ContentControl Content="{Binding ListContent}"/>
<ContentControl Content="{Binding DetailContent}"/>

<DataTemplate DataType="{x:Type vm:ListContentViewModel}">
    <views:ListContentView/>
</DataTemplate>
```

**Prism 写法：**

第一步，XAML 声明区域：

```xml
<ContentControl Grid.Column="1" prism:RegionManager.RegionName="ListRegion"/>
<ContentControl Grid.Column="2" prism:RegionManager.RegionName="DetailRegion"/>
```

第二步，注册可导航的 View：

```csharp
protected override void RegisterTypes(IContainerRegistry containerRegistry)
{
    containerRegistry.RegisterForNavigation<ListContentView>("ListContent");
    containerRegistry.RegisterForNavigation<DetailContentView>("DetailContent");
}
```

第三步，一行代码导航：

```csharp
public class MainViewModel : BindableBase
{
    private readonly IRegionManager _regionManager;
    public MainViewModel(IRegionManager regionManager) => _regionManager = regionManager;

    private void OnMenuSelected()
    {
        _regionManager.RequestNavigate("ListRegion", "ListContent");
        _regionManager.RequestNavigate("DetailRegion", "DetailContent");
    }
}
```

**省掉：** NavigateService.cs 整个类、MainViewModel 中的 ListContent/DetailContent 属性、MainView.xaml 中的 DataTemplate by Type 声明。

---

## 6. ViewModel 间通信：event/Action → EventAggregator

**你现在写的（两个 ViewModel 互相引用）：**

```csharp
// ListContentViewModel
public event Action<ConversationModel> ConservationAction;
// 触发
ConservationAction?.Invoke(selectedConversation);

// 建立连接
listVm.SetDetailViewModel(detailVm);  // 内部 += 订阅
```

**Prism 的 EventAggregator（完全解耦）：**

```csharp
// ① 定义消息类型
public class ConversationSelectedEvent : PubSubEvent<ConversationModel> { }

// ② 发布方 — 不知道谁在听
public class ListContentViewModel : BindableBase
{
    private readonly IEventAggregator _ea;
    public ListContentViewModel(IEventAggregator ea) => _ea = ea;

    private void OnItemSelected(ConversationModel item)
    {
        _ea.GetEvent<ConversationSelectedEvent>().Publish(item);
    }
}

// ③ 订阅方 — 不知道谁发的
public class DetailContentViewModel : BindableBase
{
    public DetailContentViewModel(IEventAggregator ea)
    {
        ea.GetEvent<ConversationSelectedEvent>().Subscribe(OnConversationSelected);
    }
    private void OnConversationSelected(ConversationModel c) { ... }
}
```

**差别：** 发布时间方不需要知道订阅方是谁。

---

## 7. 窗口管理：new Window().Show() → IDialogService

**你现在写的：**

```csharp
private void OnNavigateToRegister(object sender, EventArgs e)
{
    var registerView = new RegisterView();
    registerView.Show();
    this.Close();
}
```

**Prism 写法：**

```csharp
public class LoginViewModel : BindableBase
{
    private readonly IDialogService _dialogService;

    private void ShowRegister()
    {
        _dialogService.ShowDialog("RegisterView", null, result =>
        {
            if (result.Result == ButtonResult.OK) { /* 处理返回 */ }
        });
    }
}
```

ViewModel 不再 new Window()，统一由 IDialogService 管理。

---

## 总结省掉了什么

1. **Commands 文件夹** — RelayCommand.cs、AsyncRelayCommand.cs
2. **每个 ViewModel 的 OnPropertyChanged** — 继承 BindableBase 即可
3. **每个 View.xaml.cs 的 DataContext 设置** — ViewModelLocator 自动
4. **NavigateService.cs 整个类** — RegionManager 原生
5. **MainView.xaml 的 DataTemplate by Type hack** — Region 声明替代
6. **ViewModel 之间的直接引用** — EventAggregator 解耦
7. **App.xaml.cs 的 Startup 模板代码** — PrismApplication 抽象
