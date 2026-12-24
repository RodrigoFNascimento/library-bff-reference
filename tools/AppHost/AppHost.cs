var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis");

var simulatedApis = builder
    .AddDotnetProject("simulated-apis", "../SimulatedApis/SimulatedApis.csproj")
    .WithHttpHealthCheck("/identity/health");

var simulatedApisEndpoint = simulatedApis.GetEndpoint("http");

builder
    .AddDotnetProject("library-bff", "../../src/WebApi/WebApi.csproj")
    .WithEnvironment("AppAttestation__JwksUrl", $"{simulatedApisEndpoint}/app-attestation/jwks")
    .WithEnvironment("Cache__Provider", "Redis")
    .WithEnvironment("Cache__ConnectionString", redis)
    .WithEnvironment("ExternalApis__AppManagement__Url", $"{simulatedApisEndpoint}/app-management/")
    .WithEnvironment("ExternalApis__Branches__Url", $"{simulatedApisEndpoint}/branches/")
    .WithEnvironment("ExternalApis__Circulation__Url", $"{simulatedApisEndpoint}/circulation/")
    .WithEnvironment("ExternalApis__DigitalLibrary__Url", $"{simulatedApisEndpoint}/digital-library/")
    .WithEnvironment("ExternalApis__Fines__Url", $"{simulatedApisEndpoint}/fines/")
    .WithEnvironment("ExternalApis__Identity__Url", $"{simulatedApisEndpoint}/identity/")
    .WithEnvironment("ExternalApis__Members__Url", $"{simulatedApisEndpoint}/members/")
    .WithEnvironment("ExternalApis__Pins__Url", $"{simulatedApisEndpoint}/pin/")
    .WithHttpHealthCheck("/health")
    .WaitFor(redis)
    .WaitFor(simulatedApis);

await builder.Build().RunAsync();
