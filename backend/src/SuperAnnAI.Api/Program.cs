using Microsoft.AspNetCore.Identity;
using Scalar.AspNetCore;
using SuperAnnAI.Application.Extensions;
using SuperAnnAI.Infrastructure.Extensions;
using SuperAnnAI.Application.Common.Interfaces;
using SuperAnnAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using SuperAnnAI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Options
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.SectionName));

// Mock Tenant Service for initial setup
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantService, SuperAnnAI.Api.Services.TenantService>();

// Add services
builder.Services.AddOpenApi()
       .AddApplication()
       .AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Vite default
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Initial database check/migration could happen here

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors();
// app.UseAuthentication();
// app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new { Title = "SuperAnn AI API", Status = "Running", Version = "1.0.0" }));

// Basic Employer Endpoints (Mocking Vertical Slice for now)
app.MapGet("/api/employers", async (SuperAnnDbContext db) =>
{
    return await db.Employers.ToListAsync();
})
.WithName("GetEmployers")
.WithOpenApi();

app.MapPost("/api/contributions/upload", async (IFormFile file, [FromForm] string quarter, [FromForm] Guid employerId, IMediator mediator) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest("Invalid file");

    using var stream = file.OpenReadStream();
    var command = new SuperAnnAI.Application.Contributions.Commands.UploadPayrollCommand(stream, quarter, employerId);
    
    var result = await mediator.Send(command);

    return result.Success ? Results.Ok(result) : Results.BadRequest(result.Errors);
})
.WithName("UploadPayroll")
.DisableAntiforgery()
.WithOpenApi();

app.Run();

namespace SuperAnnAI.Api.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? GetTenantId()
        {
            var tenantIdHeader = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            if (Guid.TryParse(tenantIdHeader, out var tenantId))
            {
                return tenantId;
            }
            return null;
        }
    }
}
