namespace Nexcord.ViewModels
{
    public class ChatViewModels
    {
        public string ReceiverId { get; set; } // 👈 This is required
        public string ReceiverName { get; set; }
        public string MessageContent { get; set; }
        public List<Message> Messages { get; set; }
    }
}
