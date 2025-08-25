using ChatCalcMvc.Models;
using ChatCalcMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatCalcMvc.Controllers.Api;

[ApiController]
[Route("api/calc")]
public class CalcController : ControllerBase
{
    private readonly IArithmeticService _arith;
    private readonly INumberToWordsService _words;
    private readonly IActivityService _activity;

    public CalcController(IArithmeticService arith, INumberToWordsService words, IActivityService activity)
    {
        _arith = arith; _words = words; _activity = activity;
    }

    [HttpPost]
    public async Task<ActionResult<CalcResponse>> Post([FromBody] CalcRequest req)
    {
        if (User?.Identity?.IsAuthenticated != true) return Unauthorized();

        try
        {
            var result = _arith.Evaluate(req.Expression);
            var resultWords = _words.ToWords(result);
            await _activity.LogCalcAsync(User.GetUserId(), req.Expression, result, resultWords);

            return Ok(new CalcResponse(true, null, req.Expression, result.ToString("G", System.Globalization.CultureInfo.InvariantCulture), resultWords, DateTime.UtcNow));
        }
        catch (DivideByZeroException)
        {
            return BadRequest(new CalcResponse(false, "Division by zero.", req.Expression, null, null, DateTime.UtcNow));
        }
        catch (Exception ex)
        {
            return BadRequest(new CalcResponse(false, ex.Message, req.Expression, null, null, DateTime.UtcNow));
        }
    }
}
