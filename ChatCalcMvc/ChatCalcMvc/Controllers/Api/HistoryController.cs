using ChatCalcMvc.Models;
using ChatCalcMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatCalcMvc.Controllers.Api;

[ApiController]
[Route("api/history")]
public class HistoryController : ControllerBase
{
    private readonly IActivityService _activity;
    public HistoryController(IActivityService activity) => _activity = activity;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Activity>>> Get([FromQuery] int take = 50)
    {
        if (User?.Identity?.IsAuthenticated != true) return Unauthorized();
        var rows = await _activity.GetRecentAsync(User.GetUserId(), Math.Clamp(take, 1, 200));
        return Ok(rows);
    }
}
