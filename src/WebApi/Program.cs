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
    app.MapOpenApi().WithDocumentPerVersion();
    app.UseSwaggerUI(options =>
    {
        foreach (var description in app.DescribeApiVersions())
            options.SwaggerEndpoint($"/openapi/{description.GroupName}.json", description.GroupName);
    });
}

await app.RunAsync();
