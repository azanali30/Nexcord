using Nexcord.Models;

public class Message
{
    public int Id { get; set; }

    public string SenderId { get; set; } = null!;
    public ApplicationUser Sender { get; set; } = null!;

    public string ReceiverId { get; set; } = null!;
    public ApplicationUser Receiver { get; set; } = null!;

    public string Content { get; set; } = null!;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; internal set; }
}
