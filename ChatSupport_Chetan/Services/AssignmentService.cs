using ChatSupport_Chetan.Models;

namespace ChatSupport_Chetan.Services
{
    public class AssignmentService
    {
        public Agent AssignAgent(List<Agent> agents)
        {
            var ordered = agents
                .Where(a => a.ShiftActive && a.ActiveChats < a.Capacity)
                .OrderBy(a => a.Seniority)   // Junior → Senior
                .ThenBy(a => a.ActiveChats)
                .ToList();

            if (!ordered.Any())
                return null;

            var agent = ordered.First();
            agent.ActiveChats++;
            return agent;
        }
    }
}
