using LexFlow.Application.Interfaces;
using LexFlow.Application.Options;
using LexFlow.Application.Services;
using LexFlow.Infrastructure;
using Scalar.AspNetCore;

// =============================================================================
// Program.cs — the composition root of the API.
//
// It has two phases:
//   1. Build phase   — register services in the DI container (builder.Services)
//                      and load configuration (builder.Configuration).
//   2. Pipeline phase — after builder.Build(), configure the middleware pipeline
//                      that every HTTP request flows through, in order.
// =============================================================================

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. BUILD PHASE — service registration
// ---------------------------------------------------------------------------

// MVC controllers: discovers classes deriving from ControllerBase.
builder.Services.AddControllers();

// OpenAPI document generation (served at /openapi/v1.json in Development).
builder.Services.AddOpenApi();

// TimeProvider abstracts "now" so code depending on time can be unit tested
// with a fixed clock instead of DateTime.UtcNow.
builder.Services.AddSingleton(TimeProvider.System);

// Strongly typed configuration: binds the "AppInfo" section of
// appsettings*.json / environment variables to AppInfoOptions.
// ValidateOnStart makes the app fail fast at startup if config is invalid.
builder.Services
    .AddOptions<AppInfoOptions>()
    .Bind(builder.Configuration.GetSection(AppInfoOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IAppInfoService, AppInfoService>();

// Database (Chapter 2). The connection string is a secret: locally it comes from
// user secrets, in AWS from an environment variable (ConnectionStrings__LexFlow).
// Fail fast at startup instead of failing on the first database call.
var connectionString = builder.Configuration.GetConnectionString("LexFlow")
    ?? throw new InvalidOperationException(
        "Connection string 'LexFlow' is missing. Locally, set it with " +
        "`dotnet user-secrets set \"ConnectionStrings:LexFlow\" \"...\" --project LexFlow.Api` " +
        "(see docs/learning/ch02-guide.md, Setup).");

builder.Services.AddInfrastructure(connectionString, builder.Environment.IsDevelopment());

var app = builder.Build();

// ---------------------------------------------------------------------------
// 2. PIPELINE PHASE — middleware, executed in the order registered
// ---------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                 // GET /openapi/v1.json
    app.MapScalarApiReference();      // Interactive API docs at /scalar
}

// Note: HTTPS redirection and authorization are intentionally omitted for now.
// Locally the React dev server proxies /api to this API over HTTP; in AWS
// (Chapter 9) HTTPS will be terminated at the load balancer.

app.MapControllers();

app.Run();
