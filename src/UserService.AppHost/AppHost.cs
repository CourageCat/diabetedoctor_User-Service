var builder = DistributedApplication.CreateBuilder(args);
var kafka = builder.AddConnectionString("kafka");
builder.AddProject<Projects.UserService_Api>("userservice-web").WithReference(kafka);

builder.Build().Run();
