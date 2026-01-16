using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorSystem.Domain;

namespace ElevatorSystem.Services.Interfaces
{
    public interface IRequestService
    {
        bool AddHallRequest(Request request);

        Request? GetHallRequest(int floor);

        //? GetNextHallRequest();
        //IEnumerable<Request> DrainCarRequestsForElevator(int elevatorId);

        bool HasPendingHallRequestOnFloor(int floor);

        void ClearHallRequestForFloor(int floor);
    }
}
