using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;
using Nexcord.Data; // Assuming your DbContext is here
using Nexcord.Models; // Assuming your Message and User models are here
using System.Security.Claims;
using Microsoft.EntityFrameworkCore; // For Include()

namespace Nexcord.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context; // Use your actual DbContext name

        public ChatHub(ApplicationDbContext context) // Inject your DbContext
        {
            _context = context;
        }

        // Method called by the client to send a direct message
        public async Task SendDirectMessage(string receiverId, string content)
        {
            // Get sender ID from the current user's claims
            var senderId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(senderId))
            {
                // Handle case where sender ID is not found (e.g., user not authenticated)
                throw new HubException("User not authenticated.");
            }

            // 1. Save message to database
            var newMessage = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                CreatedAt = DateTime.UtcNow,
                // EditedAt = null // Assuming this is handled on edit
            };

            _context.Messages.Add(newMessage);
            await _context.SaveChangesAsync();

            // Retrieve sender and receiver details for broadcasting
            var sender = await _context.Users.FirstOrDefaultAsync(u => u.Id == senderId);
            var receiver = await _context.Users.FirstOrDefaultAsync(u => u.Id == receiverId);

            // Prepare message data to send back to clients
            var messageData = new
            {
                id = newMessage.Id, // Assuming your Message model has an 'Id' property
                senderId = newMessage.SenderId,
                receiverId = newMessage.ReceiverId,
                content = newMessage.Content,
                createdAt = newMessage.CreatedAt,
                sender = new
                {
                    fullName = sender?.UserName, // Or whatever property holds the display name
                    avatarUrl = sender?.AvatarUrl // Assuming User model has AvatarUrl
                }
            };

            // 2. Deliver message to sender and receiver in real-time
            // Send to the sender (current user)
            await Clients.User(senderId).SendAsync("ReceiveDirectMessage", messageData);

            // Send to the receiver (if they are online and connected to the hub)
            if (senderId != receiverId) // Don't send twice if sending to self
            {
                await Clients.User(receiverId).SendAsync("ReceiveDirectMessage", messageData);
            }
        }

        // You might also want methods for connecting/disconnecting,
        // or marking messages as read, etc.
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                // Optionally update user status to online in DB
                // Or manage connections in a service
            }
            await base.OnConnectedAsync();
        }


        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                // Optionally update user status to offline in DB
            }
            await base.OnDisconnectedAsync(exception);
        }

    }
}
