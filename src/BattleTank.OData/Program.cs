using BattleTank.Domain;
using BattleTank.OData;
using Microsoft.AspNetCore.OData;
using BattleTank.ServiceDefaults;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddCosmosDbContext<BattleTankContext>("cosmos", "battle-tank");

builder.Services
    .AddControllers()
    .AddOData(options =>
    {
        options.AddRouteComponents("odata", GetEdmModel());
        options.Select().Filter().OrderBy().Expand().Count().SetMaxTop(100);
    });

var app = builder.Build();

app.MapDefaultEndpoints(); 

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

// Questo crea il database e i container (definiti in OnModelCreating) se non esistono.
// Perfetto per l'emulatore.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BattleTankContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.Run();
return;

static IEdmModel GetEdmModel()
{
    ODataConventionModelBuilder builder = new();
    
    builder.EntitySet<Player>("Players");
    
    return builder.GetEdmModel();
}