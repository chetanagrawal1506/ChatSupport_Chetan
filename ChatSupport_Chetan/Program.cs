using ChatSupport_Chetan.BackgroundJobs;
using ChatSupport_Chetan.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<QueueService>();
builder.Services.AddSingleton<AgentService>();
builder.Services.AddSingleton<AssignmentService>();
builder.Services.AddSingleton<MonitorService>();
builder.Services.AddHostedService<PollMonitorWorker>();

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();