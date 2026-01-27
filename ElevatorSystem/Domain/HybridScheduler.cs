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
            // Consider all elevators (idle + moving in the requested direction) & choose by lowest ETA
            var elegibleElevators = elevators
                .Where(e => e.State == ElevatorState.Idle ||
                    (e.State == ElevatorState.MovingUp && request.Direction == Direction.Up) ||
                    (e.State == ElevatorState.MovingDown && request.Direction == Direction.Down))
                .OrderBy(e => CalculateETA(e, request.Floor))
                .ToList();

            if (elegibleElevators.Any())
                return elegibleElevators.First();

            // fallback if there is no idle or moving in the request direction: choose closest elevator regardless of direction
            return elevators
                .OrderBy(e => Math.Abs(e.CurrentFloor - request.Floor))
                .First();
        }

        private int CalculateETA(Elevator elevator, int targetFloor)
        {
            int eta = 0;

            // Floors to travel
            int floorsToTravel = Math.Abs(elevator.CurrentFloor - targetFloor);
            eta += floorsToTravel * _settings.PerFloorTravelTimeMs;

            // Intermediate stops in same direction
            foreach (var stop in elevator.CarRequests)
            {
                bool sameDirection = (elevator.State == ElevatorState.MovingUp && stop.Floor > elevator.CurrentFloor && stop.Floor < targetFloor)
                                  || (elevator.State == ElevatorState.MovingDown && stop.Floor < elevator.CurrentFloor && stop.Floor > targetFloor);

                if (sameDirection)
                {
                    eta += _settings.PassengerExchangeTimeMs;
                }
            }

            // Exchange time at target floor
            eta += _settings.PassengerExchangeTimeMs;

            return eta;
        }
    }
}
