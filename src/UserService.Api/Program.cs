using Microsoft.AspNetCore.Server.Kestrel.Core;
using UserService.Api.DependencyInjection.Extensions;
using UserService.Application.DependencyInjection.Extensions;
using UserService.Infrastructure.DependencyInjection.Extensions;
using UserService.Persistence;
using UserService.Persistence.DependencyInjection.Extensions;
using UserService.Persistence.SeedData;
using UserService.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.ConfigureApiService();
builder.ConfigureApplicationService();
builder.ConfigurePersistenceServices();
builder.ConfigureInfrastructureService();
// Cấu hình Kestrel hỗ trợ HTTP/2
builder.WebHost.ConfigureKestrel(options =>
{
    // Lấy cổng từ biến môi trường (Azure sẽ cung cấp)
    var portEnv = Environment.GetEnvironmentVariable("PORT");

    if (!string.IsNullOrEmpty(portEnv))
    {
        // Chạy trên Azure App Service
        options.ListenAnyIP(int.Parse(portEnv), listenOptions =>
        {
            listenOptions.Protocols = HttpProtocols.Http1AndHttp2;
            listenOptions.UseHttps();
        });
    }
});

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
}

// Seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();

    SeedData.Seed(context, builder.Configuration);
}

app.ConfigureMiddleware();

app.UseHttpsRedirection();

app.Run();