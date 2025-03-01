using Carter;
using UserService.DependencyInjection.Extensions;
using UserService.Infrastructure.DependencyInjection.Extentions;
using UserService.Presentation.Endpoints.Version_1;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddWebService();
builder.Services.AddInfrastuctureService();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.ConfigureSwagger();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapCarter();
app.NewVersionedApi("UserService")
    .MapUserApiV1();

app.Run();