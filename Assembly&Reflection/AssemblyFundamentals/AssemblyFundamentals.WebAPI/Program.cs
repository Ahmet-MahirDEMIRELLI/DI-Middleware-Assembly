using AssemblyFundamentals.MyEndpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddMyEndpoints();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapEndpoints();

app.Run();
