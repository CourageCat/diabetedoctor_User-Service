var builder = WebApplication.CreateBuilder(args);

builder.ConfigureWebService();
builder.ConfigureApplicationService();
builder.ConfigureInfrastructureService();
builder.ConfigurePersistenceServices();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocal3000", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();
app.UseCors("AllowLocal3000");
app.ConfigureMiddleware();

app.Run();