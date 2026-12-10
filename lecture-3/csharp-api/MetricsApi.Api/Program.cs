using MetricsApi.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddSingleton<MeasurementService>();

var app = builder.Build();

app.MapPost("/api/temperature", (TemperatureMeasurement measurement, MeasurementService service) => 
{ 
    var created = service.Add(measurement);
    return created is not null
        ? Results.Created($"/api/temperature/{created.Id}", created)
        : Results.Conflict();
});

// https://localhost:8000/api/temperature
// https://localhost:8000/api/temperature?id=e6d487c4-0933-497f-9c53-e2318387e33a
app.MapGet("/api/temperature", (string? id, MeasurementService service) =>
{
    if (id is null)
        return Results.Ok(service.GetAll());

    var measurement = service.GetById(id);
    return measurement is not null
        ? Results.Ok(measurement)
        : Results.NotFound();
});

// https://localhost:8000/api/temperature
// https://localhost:8000/api/temperature/e6d487c4-0933-497f-9c53-e2318387e33a
app.MapGet("/api/temperature/{id}", (string id, MeasurementService service) =>
{
    if (id is null)
        return Results.Ok(service.GetAll());

    var measurement = service.GetById(id);
    return measurement is not null
        ? Results.Ok(measurement)
        : Results.NotFound();
});

app.Run();