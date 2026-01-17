namespace ChatSupport_Chetan.Models
{
    public class Agent
    {
        public string AgentId { get; set; }
        public Seniority Seniority { get; set; }
        public int ActiveChats { get; set; }
        public bool ShiftActive { get; set; } = true;

        public double Efficiency => Seniority switch
        {
            Seniority.Junior => 0.4,
            Seniority.Mid => 0.6,
            Seniority.Senior => 0.8,
            Seniority.TeamLead => 0.5,
            _ => 0.4
        };

        public int Capacity => (int)Math.Floor(10 * Efficiency);
    }
}
