using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/apple")]
public class AppleWebHookController : ControllerBase
{
    [HttpPost("webhook")]
    public IActionResult Webhook([FromBody] object payload)
    {
        Console.WriteLine("APPLE NOTIFICATION RECEIVED:");
        Console.WriteLine(payload?.ToString());

        return Ok(new { status = "received" });
    }
}
