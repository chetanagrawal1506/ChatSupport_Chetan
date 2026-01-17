using ChatSupport_Chetan.Models;
using ChatSupport_Chetan.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatSupport_Chetan.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly QueueService _queue;
        private readonly AgentService _agents;
        private readonly AssignmentService _assigner;

        public ChatController(
            QueueService queue,
            AgentService agents,
            AssignmentService assigner)
        {
            _queue = queue;
            _agents = agents;
            _assigner = assigner;
        }

        [HttpPost("session")]
        public IActionResult CreateSession()
        {
            var session = new ChatSession();

            if (!_queue.Enqueue(session, _agents.MaxQueueSize))
                return Conflict("QUEUE_FULL");

            var agent = _assigner.AssignAgent(_agents.Agents);
            if (agent != null)
            {
                session.AssignedAgentId = agent.AgentId;
                session.Status = ChatStatus.Assigned;
            }

            return Ok(session);
        }

        [HttpGet("session/{id}/poll")]
        public IActionResult Poll(string id)
        {
            var session = _queue.Sessions.FirstOrDefault(x => x.SessionId == id);
            if (session == null)
                return NotFound();

            session.LastPolledAt = DateTime.UtcNow;
            session.PollCount++;

            return Ok(session);
        }
    }
}
