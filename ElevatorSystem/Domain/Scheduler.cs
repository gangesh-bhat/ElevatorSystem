using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Domain
{
    public interface IScheduler
    {
        Elevator AssignElevator(IEnumerable<Elevator> elevators, Request request);
    }

    // Naive nearest-car strategy; future: add direction-aware selection to reduce yo-yoing.
    public class NearestElevatorScheduler : IScheduler
    {
        public Elevator AssignElevator(IEnumerable<Elevator> elevators, Request request)
        {
            return elevators
                .OrderBy(e => Math.Abs(e.CurrentFloor - request.Floor))
                .First();
        }
    }

    // Optional round-robin strategy for demonstration.
    public class RoundRobinScheduler : IScheduler
    {
        private int _index = 0;
        public Elevator AssignElevator(IEnumerable<Elevator> elevators, Request request)
        {
            var list = elevators.ToList();
            var elevator = list[_index % list.Count];
            _index++;
            return elevator;
        }
    }
}
