using Microsoft.AspNetCore.SignalR;

namespace ElevatorSystem.API.Services
{
    public class ElevatorHub : Hub
    {
        //Elevator UI will listen to this event to show live indicator
        public async Task BroadcastElevatorState(int elevatorId, int currentFloor, string direction)
        {
            await Clients.All.SendAsync("ElevatorStateChanged", new
            {
                ElevatorId = elevatorId,
                CurrentFloor = currentFloor,
                Direction = direction
            });
        }
    }
}
