using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorSystem.Domain;
using ElevatorSystem.Services.Interfaces;

namespace ElevatorSystem.Services
{
    public class ElevatorGroup
    {
        private readonly IList<Elevator> _elevators;
        private readonly ISchedulerService _schedulerService;
        private readonly IRequestService _requests;

        public IReadOnlyList<Elevator> Elevators => _elevators.ToList();

        public ElevatorGroup(IList<Elevator> elevators,
                             ISchedulerService schedulerService,
                             IRequestService requests)
        {
            _elevators = elevators;
            _schedulerService = schedulerService;
            _requests = requests;
        }

        public void HandleHallRequest(Request request,
                                      Action<string> log,
                                      Func<int, bool> hasPendingHallRequest,
                                      Action<int> clearHallRequest)
        {
            if (_requests.AddHallRequest(request))
            {
                var elevator = _schedulerService.AssignElevator(request);

                // Enqueue hall request into assigned elevator’s car queue
                elevator.AddCarRequest(new Request(request.Floor, elevator.Id));

                log?.Invoke($"[ASSIGN-HALL] Request floor {request.Floor} ({request.Direction}) -> Elevator {elevator.Id}");
            }
            else
            {
                log?.Invoke($"[INVALID-HALL] Request floor {request.Floor} rejected.");
            }
        }

        public void HandleCarRequest(Request request,
                                     Action<string> log,
                                     Func<int, bool> hasPendingHallRequest,
                                     Action<int> clearHallRequest)
        {
            var elevator = GetElevatorById(request.ElevatorId!.Value);
            if (elevator.AddCarRequest(request))
            {
                log?.Invoke($"[ASSIGN-CAR] Elevator {elevator.Id} assigned car request to floor {request.Floor}");
            }
            else
            {
                log?.Invoke($"[INVALID-CAR] Request floor {request.Floor} rejected for Elevator {elevator.Id}");
            }
        }

        public IEnumerable<Elevator> GetElevators() => _elevators;

        private Elevator GetElevatorById(int id) => _elevators.First(e => e.Id == id);

        public void ClearAssignedElevatorQueue(int elevatorId, int floor)
        {
            var elevator = GetElevatorById(elevatorId);
            elevator.RemoveCarRequestForFloor(floor);
        }
    }
}
