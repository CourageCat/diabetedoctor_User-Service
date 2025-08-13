using UserService.Api.DependencyInjection.Extensions;
using UserService.Api.Protos.Wallet;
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
//builder.Services.AddGrpc();


var app = builder.Build();

app.MapDefaultEndpoints();
//app.MapGrpcService<WalletProtoService>();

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