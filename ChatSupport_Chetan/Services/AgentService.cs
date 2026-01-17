using ChatSupport_Chetan.Models;

namespace ChatSupport_Chetan.Services
{
    public class AgentService
    {
        public List<Agent> Agents { get; } = new()
    {
        new Agent { AgentId="A1", Seniority=Seniority.TeamLead },
        new Agent { AgentId="A2", Seniority=Seniority.Mid },
        new Agent { AgentId="A3", Seniority=Seniority.Mid },
        new Agent { AgentId="A4", Seniority=Seniority.Junior }
    };

        public int TotalCapacity =>
            Agents.Where(a => a.ShiftActive)
                  .Sum(a => a.Capacity);

        public int MaxQueueSize =>
            (int)Math.Floor(TotalCapacity * 1.5);
    }
}
