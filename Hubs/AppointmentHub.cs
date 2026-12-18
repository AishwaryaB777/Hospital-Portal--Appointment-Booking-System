using Microsoft.AspNetCore.SignalR;

namespace ASPCoreProjectHospital.Hubs
{
    // Every logged-in doctor joins a private group "doctor-<id>".
    // To update that doctor's screen, send a message to their group.
    public class AppointmentHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var session = Context.GetHttpContext()?.Session;

            int? did = session?.GetInt32("DId");
            if (did != null)
                await Groups.AddToGroupAsync(Context.ConnectionId, $"doctor-{did}");

            int? pid = session?.GetInt32("PId");
            if (pid != null)
                await Groups.AddToGroupAsync(Context.ConnectionId, $"patient-{pid}");

            await base.OnConnectedAsync();
        }

        // called by the booking page when a patient picks a doctor
        public Task Watch(int did) => Groups.AddToGroupAsync(Context.ConnectionId, $"watch-{did}");
        public Task Unwatch(int did) => Groups.RemoveFromGroupAsync(Context.ConnectionId, $"watch-{did}");
    }
}