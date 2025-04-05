var builder = WebApplication.CreateBuilder(args);

builder.ConfigureWebService();
builder.ConfigureApplicationService();
builder.ConfigureInfrastructureService();
builder.ConfigurePersistenceServices();

var app = builder.Build();

app.ConfigureMiddleware();

app.Run();