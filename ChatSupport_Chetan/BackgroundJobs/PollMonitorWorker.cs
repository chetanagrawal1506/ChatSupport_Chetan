using ChatSupport_Chetan.Services;

namespace ChatSupport_Chetan.BackgroundJobs
{
    public class PollMonitorWorker : BackgroundService
    {
        private readonly QueueService _queueService;
        private readonly MonitorService _monitor;

        public PollMonitorWorker(
            QueueService queueService,
            MonitorService monitor)
        {
            _queueService = queueService;
            _monitor = monitor;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _monitor.MonitorSessions(_queueService.Sessions);
                await Task.Delay(1000, stoppingToken);
            }
        }
    }

}
