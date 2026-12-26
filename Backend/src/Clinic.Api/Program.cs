using Clinic.Api.Extensions;
using Clinic.Application;
using Clinic.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddStaffAuthentication(builder.Configuration);
builder.Services.AddApiLayer(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseApiLayer();

app.Run();