using AITest.Server.Data;
using AITest.Server.Hubs;
using Microsoft.EntityFrameworkCore;

//支持EFCore的数据库上下文
var builder = WebApplication.CreateBuilder(args);

//配置DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 添加 Controllers
builder.Services.AddControllers();
// 添加SignalR服务
builder.Services.AddSignalR();
// 配置 CORS 策略
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5141")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 映射 Controllers
app.MapControllers();
// 使用 CORS
app.UseCors("CorsPolicy");
// 映射 SignalR Hub
app.MapHub<ChatHub>("/chatHub");

app.Run();
