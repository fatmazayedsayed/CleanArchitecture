using Microsoft.Extensions.Configuration;
using Aspire.Hosting;
using System;

// Set environment variables
Environment.SetEnvironmentVariable("ASPIRE_ALLOW_UNSECURED_TRANSPORT", "true");
Environment.SetEnvironmentVariable("DOTNET_DASHBOARD_OTLP_ENDPOINT_URL", "http://localhost:4317");
Environment.SetEnvironmentVariable("DOTNET_DASHBOARD_OTLP_HTTP_ENDPOINT_URL", "http://localhost:4318");

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

// Let Aspire automatically handle the connection string from appsettings.json
// This will look for "ConnectionStrings:clean-architecture" in configuration
IResourceBuilder<IResourceWithConnectionString> database = builder.AddConnectionString("DefaultConnection");

builder.AddProject("web-api", "../Web.Api/Web.Api.csproj")
    .WithReference(database);

builder.Build().Run();
