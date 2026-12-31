using System.Net;
using ClassCast.Shared;
using ClassCast.Web.Services;
using Microsoft.AspNetCore.SignalR;

namespace ClassCast.Web.Hubs;

public class ClassroomHub(SessionService sessions) : Hub
{
    public async Task<string> CreateSession()
    {
        CheckTeacher();
        await Groups.AddToGroupAsync(Context.ConnectionId, "teacher");
        return sessions.CreateSession();
    }

    public void EndSession()
    {
        CheckTeacher();
        sessions.EndSession();
    }

    // Only the teacher laptop itself may use these methods
    private void CheckTeacher()
    {
        var ip = Context.GetHttpContext()?.Connection.RemoteIpAddress;
        if (ip == null || !IPAddress.IsLoopback(ip))
            throw new HubException("Teacher only.");
    }
}