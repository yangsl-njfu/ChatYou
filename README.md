# AITest

基于 .NET 10 的全栈聊天应用，采用 C/S 架构。

## 技术栈

| 层级 | 技术 |
|------|------|
| 客户端 | WPF (.NET 10, net10.0-windows) + MVVM |
| 服务端 | ASP.NET Core 10 + Web API |
| 数据库 | MySQL (Entity Framework Core) |
| 实时通信 | SignalR |

## 项目结构

```
AITest/
├── AITest.Client/          # WPF 桌面客户端
│   ├── Commands/           # MVVM 命令封装 (RelayCommand, AsyncRelayCommand)
│   ├── DTOs/               # 数据传输对象
│   ├── Helpers/            # 辅助类
│   ├── Models/             # 数据模型 (User, Message, Conversation)
│   ├── Services/           # 服务层 (接口 + 实现)
│   ├── ViewModels/         # 视图模型
│   └── Views/              # XAML 视图
├── AITest.Server/          # ASP.NET Core 后端服务
│   ├── Controllers/        # API 控制器 (Chat, Conversation, User)
│   ├── Data/               # EF Core DbContext
│   ├── DTOs/               # 数据传输对象
│   ├── Hubs/               # SignalR Hub
│   ├── Migrations/         # 数据库迁移
│   └── Models/             # 实体模型
└── AITest.slnx             # 解决方案文件
```

## 功能

- 用户注册与登录
- 会话列表管理
- 实时聊天（REST API + SignalR）
- 客户端内部导航

## 运行

```bash
# 启动服务端
dotnet run --project AITest.Server

# 启动客户端
dotnet run --project AITest.Client
```

## 依赖注入

客户端通过 `App.xaml.cs` 中的 `ServiceCollection` 统一注册服务、ViewModel 和 View，启动时展示主界面。
