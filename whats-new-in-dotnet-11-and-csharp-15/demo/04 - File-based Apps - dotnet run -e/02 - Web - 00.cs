#:sdk Microsoft.NET.Sdk.Web

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", (IHostEnvironment environment) => $"Welcome to {environment.EnvironmentName}!");

app.Run();
