using ChatSupport_Chetan.Models;

namespace ChatSupport_Chetan.Services
{
    public class QueueService
    {
        private readonly Queue<ChatSession> _queue = new();

        public IReadOnlyCollection<ChatSession> Sessions => _queue.ToList();

        public bool Enqueue(ChatSession session, int maxQueueSize)
        {
            if (_queue.Count >= maxQueueSize)
                return false;

            _queue.Enqueue(session);
            return true;
        }

        public ChatSession Dequeue() =>
            _queue.Count > 0 ? _queue.Dequeue() : null;
    }
}
