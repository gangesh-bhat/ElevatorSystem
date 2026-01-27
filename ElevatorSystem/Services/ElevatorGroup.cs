using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorSystem.Domain;
using ElevatorSystem.Services.Interfaces;

namespace ElevatorSystem.Services
{
    public class ElevatorGroup : IElevatorGroup
    {
        private readonly IEnumerable<Elevator> _elevators;
        private readonly ISchedulerService _schedulerService;
        private readonly IRequestService _requests;
        private readonly ILoggingService _logger;

        public IReadOnlyList<Elevator> Elevators => _elevators.ToList();

        public ElevatorGroup(IEnumerable<Elevator> elevators,
                             ISchedulerService schedulerService,
                             IRequestService requests,
                             ILoggingService logger)
        {
            _elevators = elevators;
            _schedulerService = schedulerService;
            _requests = requests;
            _logger = logger;
        }

        public bool SubmitHallRequest(Request request)
        {
            return HandleHallRequest(request,
                              _logger.Log,
                              _requests.HasPendingHallRequestOnFloor,
                              _requests.ClearHallRequestForFloor);
        }

        public bool HandleHallRequest(Request request,
                                      Func<string, Task> log,
                                      Func<int,int, bool> hasPendingHallRequest,
                                      Action<int> clearHallRequest)
        {
            if (_requests.AddHallRequest(request))
            {
                var elevator = _schedulerService.AssignElevator(request);

                // Enqueue hall request into assigned elevator’s car queue
                elevator.AddCarRequest(new Request(request.Floor, elevator.Id));

                log?.Invoke($"[ASSIGN-HALL] Request floor {request.Floor} ({request.Direction}) -> Elevator {elevator.Id}");

                return true;
            }
            else
            {
                log?.Invoke($"[INVALID-HALL] Request floor {request.Floor} rejected.");

                return false;
            }
        }

        public bool SubmitCarRequest(Request request)
        {
            return HandleCarRequest(request,
                              _logger.Log,
                              _requests.HasPendingHallRequestOnFloor,
                              _requests.ClearHallRequestForFloor);
        }

        public bool HandleCarRequest(Request request,
                                     Func<string, Task> log,
                                     Func<int, int, bool> hasPendingHallRequest,
                                     Action<int> clearHallRequest)
        {
            var elevator = GetElevatorById(request.ElevatorId!.Value);
            if (elevator.AddCarRequest(request))
            {
                log?.Invoke($"[ASSIGN-CAR] Floor {request.Floor} car request assgined to Elevator {elevator.Id}");
                return true;
            }
            else
            {
                log?.Invoke($"[INVALID-CAR] Request floor {request.Floor} rejected for Elevator {elevator.Id}");
                return false;
            }
        }

        public IEnumerable<Elevator> GetElevators() => _elevators;

        public Elevator GetElevatorById(int id) => _elevators.FirstOrDefault(e => e.Id == id);

        public void ClearAssignedElevatorQueue(int elevatorId, int floor)
        {
            var elevator = GetElevatorById(elevatorId);
            elevator.RemoveCarRequestForFloor(floor);
        }
    }
}
