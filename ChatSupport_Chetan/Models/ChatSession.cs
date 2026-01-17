namespace ChatSupport_Chetan.Models
{
    public class ChatSession
    {
        public string SessionId { get; set; } = Guid.NewGuid().ToString();
        public ChatStatus Status { get; set; } = ChatStatus.Queued;
        public string AssignedAgentId { get; set; }
        public DateTime LastPolledAt { get; set; } = DateTime.UtcNow;
        public int PollCount { get; set; } = 0;
    }
}
