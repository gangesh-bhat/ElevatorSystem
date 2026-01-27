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

        bool HasPendingHallRequestOnFloor(int floor, int direction);

        void ClearHallRequestForFloor(int floor);
    }
}
