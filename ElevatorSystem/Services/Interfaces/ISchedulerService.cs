using ElevatorSystem.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Services.Interfaces
{
    public interface ISchedulerService
    {
        Elevator AssignElevator(Request request);
    }
}
