using HallPassport.Server.Data;
using HallPassport.Server.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var app = builder.Build();

var api = app.MapGroup("/api");

api.MapGet("/halls", () => SampleHalls.All);

api.MapGet("/halls/{id:int}", (int id) =>
    SampleHalls.All.FirstOrDefault(h => h.Id == id) is Hall hall
        ? Results.Ok(hall)
        : Results.NotFound());

app.MapDefaultEndpoints();
app.UseFileServer();

app.Run();