using Measurements.Api.Endpoints;
using Measurements.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<MeasurementService>();

var app = builder.Build();

app.MapTemperatureEndpoints();

app.Run();
