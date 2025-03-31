using UserService.Contract.Exceptions.Middlewares;
using UserService.ProtoEndpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddWebService();
builder.AddInfrastructureService();
builder.AddApplicationService();
builder.AddPersistenceServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.ConfigureSwagger();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapCarter();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapGrpcService<UserProtoEndpoint>();

app.Map("/userservice", () =>
{
    return Results.Ok("Hello world");
});

app.NewVersionedApi("User")
    .MapUserApiV1();

app.NewVersionedApi("Hospital")
    .MapHospitalApiV1();

app.UseHttpsRedirection();
app.Run();