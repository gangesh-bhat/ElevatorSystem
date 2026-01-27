using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using ElevatorSystem.Services.Interfaces;

namespace ElevatorSystem.API.Services
{
    public class ElevatorWorkerService: BackgroundService
    {
        private readonly IEnumerable<Elevator> _elevators;
        private readonly IElevatorGroup _group;
        private readonly IRequestService _requests;
        private readonly IElevatorNotifier _notifier;
        private readonly ILoggingService _logger;

        public ElevatorWorkerService(IEnumerable<Elevator> elevators,
                                            IElevatorGroup group,
                                            IRequestService requests,
                                            IElevatorNotifier notifier,
                                            ILoggingService logger)
        {
            _elevators = elevators;
            _group = group;
            _requests = requests;
            _notifier = notifier;
            _logger = logger;

            foreach (var elevator in _elevators)
            {
                elevator.ElevatorMoved += async (sender, args) =>
                {
                    await _notifier.ElevatorStateChanged(args.ElevatorId, args.Floor, args.Direction);
                };
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var tasks = _elevators.Select(elevator =>
                elevator.ProcessRequests(
                    _logger.Log,
                    stoppingToken,
                    (floor, direction) => _requests.HasPendingHallRequestOnFloor(floor, direction),                    floor => _requests.GetHallRequest(floor),
                    floor => _requests.ClearHallRequestForFloor(floor),
                    (id, floor) => _group.ClearAssignedElevatorQueue(id, floor)
                ));

            await Task.WhenAll(tasks);
        }
    }
}
