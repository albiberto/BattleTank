using BattleTank.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Deltas;

namespace BattleTank.OData.Controllers;

public class PlayersController(BattleTankContext context, ILogger<PlayersController> logger) : ODataController
{
    [EnableQuery]
    public ActionResult<IEnumerable<Player>> Get()
    {
        try
        {
            return Ok(context.Players);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to get players");
            return ODataErrorResult("500", "Failed to get players");
        }
    }

    [EnableQuery]
    public async Task<ActionResult<Player>> Get([FromRoute] Guid key)
    {
        try
        {
            var player = await context.Players.FindAsync(key);

            return player is null
                ? NotFound("Player not found")
                : Ok(player);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to get player");
            return ODataErrorResult("500", "Failed to get player");
        }
    }

    public async Task<ActionResult> Post([FromBody] Player? player)
    {
        if (player is null) return BadRequest("Player cannot be null");

        try
        {
            await context.Players.AddAsync(player);
            await context.SaveChangesAsync();

            return Created(player);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to create player");
            return ODataErrorResult("500", "Failed to create player");
        }
    }

    public async Task<ActionResult> Put([FromRoute] Guid key, [FromBody] Player? updatedPlayer)
    {
        if (updatedPlayer is null) return BadRequest("Player cannot be null");

        try
        {
            var player = await context.Players.FindAsync(key);
            if (player is null) return NotFound("Player not found");
            
            context.Entry(player).CurrentValues.SetValues(updatedPlayer);

            await context.SaveChangesAsync();

            return Updated(player);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to update player");
            return ODataErrorResult("500", "Failed to update player");
        }
    }

    public async Task<ActionResult> Patch([FromRoute] Guid key, [FromBody] Delta<Player>? delta)
    {
        if (delta is null) return BadRequest("Player cannot be null");

        try
        {
            var player = await context.Players.FindAsync(key);

            if (player is null) return NotFound("Player not found");

            delta.Patch(player);

            await context.SaveChangesAsync();

            return Updated(player);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to update player");
            return ODataErrorResult("500", "Failed to update player");
        }
    }

    public async Task<ActionResult> Delete([FromRoute] Guid key)
    {
        try
        {
            var player = await context.Players.FindAsync(key);

            if (player is null) return NotFound("Player not found");

            context.Players.Remove(player);
            await context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to delete player");
            return ODataErrorResult("500", "Failed to delete player");
        }
    }
}