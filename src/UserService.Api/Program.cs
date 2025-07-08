using UserService.Persistence.DependencyInjection.Extensions;
using UserService.Api.DependencyInjection.Extensions;
using UserService.Application.DependencyInjection.Extensions;
using UserService.Infrastructure.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.ConfigureApiService();
builder.ConfigureApplicationService();
builder.ConfigureInfrastructureService();
builder.ConfigurePersistenceServices();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
}

app.ConfigureMiddleware();

app.UseHttpsRedirection();

app.Run();