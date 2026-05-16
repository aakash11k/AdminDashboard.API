using AdminDashboard.API.Hubs;

using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.SignalR;

namespace AdminDashboard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly IHubContext<NotificationHub> _hub;

    public NotificationController(
        IHubContext<NotificationHub> hub
    )
    {
        _hub = hub;
    }

    [HttpPost]
    public async Task<IActionResult> Send(
        [FromBody] string message
    )
    {
        await _hub.Clients.All.SendAsync(
            "ReceiveNotification",
            message
        );

        return Ok();
    }
}