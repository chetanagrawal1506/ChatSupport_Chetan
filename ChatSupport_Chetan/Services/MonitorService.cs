using ChatSupport_Chetan.Models;

namespace ChatSupport_Chetan.Services
{
    public class MonitorService
    {
        public void MonitorSessions(IEnumerable<ChatSession> sessions)
        {
            foreach (var s in sessions)
            {
                if ((DateTime.UtcNow - s.LastPolledAt).TotalSeconds > 3)
                {
                    s.Status = ChatStatus.Inactive;
                }
            }
        }
    }
}
