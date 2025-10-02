var builder = DistributedApplication.CreateBuilder(args);

var cosmosSql = builder
    .AddAzureCosmosDB("cosmos-sql")
    .RunAsEmulator();

var cosmosMongo = builder
    .AddAzureCosmosDB("cosmos-mongo")
    .RunAsEmulator();

var apiService = builder
    .AddProject<Projects.BattleTank_ApiService>("apiservice")
    .WithReference(cosmosSql)
    .WithReference(cosmosMongo)
    .WithHttpHealthCheck("/health");

var worker = builder
    .AddProject<Projects.BattleTank_Worker>("worker")
    .WithReference(cosmosSql)
    .WithReference(cosmosMongo)
    .WithReference(apiService);

builder
    .AddProject<Projects.BattleTank_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();