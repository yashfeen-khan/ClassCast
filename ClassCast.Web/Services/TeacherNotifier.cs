using ClassCast.Shared;
using ClassCast.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace ClassCast.Web.Services;

public class TeacherNotifier(SessionService sessions, IHubContext<ClassroomHub> hub) : IHostedService
{
    public Task StartAsync(CancellationToken token)
    {
        sessions.Changed += Send;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken token)
    {
        sessions.Changed -= Send;
        return Task.CompletedTask;
    }

    private void Send() =>
        _ = hub.Clients.Group("teacher").SendAsync(HubMessages.StudentsChanged, sessions.GetStudents());
}