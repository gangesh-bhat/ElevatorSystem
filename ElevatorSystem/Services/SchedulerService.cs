using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorSystem.Domain;
using ElevatorSystem.Services.Interfaces;

namespace ElevatorSystem.Services
{
    public class SchedulerService : ISchedulerService
    {
        private readonly IScheduler _scheduler;
        private readonly IEnumerable<Elevator> _elevators;

        public SchedulerService(IScheduler scheduler, IEnumerable<Elevator> elevators)
        {
            _scheduler = scheduler;
            _elevators = elevators;
        }

        public Elevator AssignElevator(Request request)
        {
            var elevator = _scheduler.AssignElevator(_elevators, request);
            elevator.AddCarRequest(request);
            return elevator;
        }
    }
}
