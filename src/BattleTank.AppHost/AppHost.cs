var builder = DistributedApplication.CreateBuilder(args);

var cosmos = builder.AddAzureCosmosDB("cosmos");

var database = cosmos.AddCosmosDatabase("battle-tank");
var players = database.AddContainer("Players", "/id");
var replays = database.AddContainer("Replays", "/id");

if (!builder.ExecutionContext.IsPublishMode) cosmos.RunAsEmulator();

var insights = builder.ExecutionContext.IsPublishMode
    ? builder.AddAzureApplicationInsights("AppInsights")
    : builder.AddConnectionString("AppInsights", "APPLICATIONINSIGHTS_CONNECTION_STRING");

var odata = builder
    .AddProject<Projects.BattleTank_OData>("odata")
    .WithReference(cosmos)
    .WithReference(insights)
    .WaitFor(cosmos)
    .WithHttpHealthCheck("/health");

// _ = builder
//     .AddProject<Projects.BattleTank_Worker>("worker")
//     .WithReference(players)
//     .WithReference(replays)
//     .WithReference(insights)
//     .WaitFor(cosmos)
//     .WithHttpHealthCheck("/health");

// builder
//     .AddProject<Projects.BattleTank_Web>("frontend")
//     .WithExternalHttpEndpoints()
//     .WithReference(odata)
//     .WithReference(insights)
//     .WaitFor(odata)
//     .WithHttpHealthCheck("/health");

builder.Build().Run();