using DeviceManagement.Api.Endpoints;
using DeviceManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IDeviceService, DeviceService>();

var app = builder.Build();

app.MapDeviceEndpoints();

app.Run();
