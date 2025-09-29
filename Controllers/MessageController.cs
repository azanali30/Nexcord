using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Nexcord.Data;
using Nexcord.Hubs;
using Nexcord.Models;

[Authorize]
public class MessageController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHubContext<ChatHub> _hub;

    public MessageController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IHubContext<ChatHub> hub)
    {
        _context = context;
        _userManager = userManager;
        _hub = hub;
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(string receiverId, string content)
    {
        var sender = await _userManager.GetUserAsync(User);
        if (sender == null || string.IsNullOrWhiteSpace(content))
            return BadRequest();

        var message = new Message
        {
            SenderId = sender.Id,
            ReceiverId = receiverId,
            Content = content
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        // Send the message via SignalR
        await _hub.Clients.User(receiverId).SendAsync("ReceiveMessage", sender.Id, content);
        await _hub.Clients.User(sender.Id).SendAsync("ReceiveMessage", sender.Id, content);


        return RedirectToAction("Chat", new { id = receiverId });

    }
}
