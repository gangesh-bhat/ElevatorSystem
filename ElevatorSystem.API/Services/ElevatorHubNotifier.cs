using ElevatorSystem.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ElevatorSystem.API.Services
{
    public class ElevatorHubNotifier : IElevatorNotifier
    {
        private readonly IHubContext<ElevatorHub> _hubContext;

        public ElevatorHubNotifier(IHubContext<ElevatorHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task ElevatorStateChanged(int elevatorId, int currentFloor, string direction)
        {
            await _hubContext.Clients.All.SendAsync("ElevatorStateChanged", new
            {
                ElevatorId = elevatorId,
                CurrentFloor = currentFloor,
                Direction = direction
            });
        }
    }
}
