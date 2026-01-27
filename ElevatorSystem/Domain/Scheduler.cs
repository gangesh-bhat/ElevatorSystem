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

    // Round-robin strategy kind of load balancing.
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
