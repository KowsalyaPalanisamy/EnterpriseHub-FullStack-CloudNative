using EnterpriseHub.API.Services;
using EnterpriseHub.API.Data;
using Microsoft.EntityFrameworkCore;
using EnterpriseHub.API.AI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


//Add DbContext Service
builder.Services.AddDbContext<EnterpriseHubDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddHttpClient<GeminiService>();
builder.Services.AddScoped<EmployeeAiService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
