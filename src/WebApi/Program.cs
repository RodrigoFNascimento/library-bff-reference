using Application;
using Infrastructure;
using WebApi;
using WebApi.Endpoints;
using WebApi.Endpoints.Authentication;
using WebApi.Endpoints.Branches;
using WebApi.Endpoints.Discovery;
using WebApi.Endpoints.Home;
using WebApi.Endpoints.Loans;
using WebApi.Endpoints.Sso;
using WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

builder.Services
    .AddWebApi()
    .AddApplication();

builder.AddInfrastructure();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseForwardedHeaders();
app.UseAuthentication();
app.UseMiddleware<TelemetryEnrichmentMiddleware>();
// Handles the exceptions of the next steps while the member and session are still in the log scope.
// The first handler remains responsible for the previous steps.
app.UseExceptionHandler();
app.UseAuthorization();

app.MapAuthenticationEndpoints();
app.MapBranchEndpoints();
app.MapDiscoveryEndpoints();
app.MapHomeEndpoints();
app.MapLoanEndpoints();
app.MapSsoEndpoints();
app.MapHealthEndpoints();

if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.MapOpenApi().WithDocumentPerVersion().AllowAnonymous();
    app.MapSwaggerUI("swagger", options =>
    {
        foreach (var description in app.DescribeApiVersions())
            options.SwaggerEndpoint($"/openapi/{description.GroupName}.json", description.GroupName);
    }).AllowAnonymous();
}

await app.RunAsync();
