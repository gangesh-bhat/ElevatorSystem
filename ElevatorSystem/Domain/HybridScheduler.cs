using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Domain
{
    public class HybridScheduler : IScheduler
    {
        private readonly ElevatorSettings _settings;

        public HybridScheduler(ElevatorSettings settings)
        {
            _settings = settings;
        }

        public Elevator AssignElevator(IEnumerable<Elevator> elevators, Request request)
        {
            // Consider all elevators (idle + moving) & choose by lowest ETA
            return elevators
                .OrderBy(e => CalculateETA(e, request.Floor))
                .First();
        }

        private int CalculateETA(Elevator elevator, int targetFloor)
        {
            int floorsToTravel = Math.Abs(elevator.CurrentFloor - targetFloor);
            return floorsToTravel * _settings.PerFloorTravelTimeMs + _settings.PassengerExchangeTimeMs;
        }
    }
}
