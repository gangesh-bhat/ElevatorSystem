using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Services.Interfaces
{
    public interface IElevatorNotifier
    {
        Task ElevatorStateChanged(int elevatorId, int currentFloor, string direction);
    }
}
