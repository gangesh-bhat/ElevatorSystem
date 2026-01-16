using ElevatorSystem.Domain;
using ElevatorSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace ElevatorSystem.Services
{
    // Services/ElevatorSimulation.cs
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Options;

    public class ElevatorSimulation
    {
        private readonly ElevatorSettings _settings;
        private readonly ILoggingService _logger;
        private readonly ElevatorGroup _group;
        private readonly IRequestService _requests;
        private readonly Random _random = new();

        public ElevatorSimulation(
            IOptions<ElevatorSettings> settings,
            ILoggingService logger,
            ElevatorGroup group,
            IRequestService requests)
        {
            _settings = settings.Value;
            _logger = logger;
            _group = group;
            _requests = requests;
        }

        public async Task RunAsync()
        {
            _logger.Log("[SYSTEM] Starting simulation with hybrid ETA scheduling...");
            _logger.Log($"Floors={_settings.Floors}, Elevators={_settings.NoOfElevators}, Strategy={_settings.SchedulerStrategy}");

            var cts = new CancellationTokenSource();

            foreach (var elevator in _group.GetElevators())
            {
                Task.Run(() => elevator.ProcessRequests(
                    _logger.Log,
                    cts.Token,
                    _requests.HasPendingHallRequestOnFloor,
        _requests.GetHallRequest,
        _requests.ClearHallRequestForFloor,
        _group.ClearAssignedElevatorQueue));
            }

            // Generate mixed requests
            for (int i = 0; i < _settings.RequestCount; i++)
            {
                Console.ReadKey();

                bool car = _random.Next(0, 2) == 0;

                if (car)
                {
                    var elevator = _group.GetElevators().OrderBy(_ => _random.Next()).First();
                    int dest = _random.Next(1, _settings.Floors + 1);
                    var req = new Request(dest, elevator.Id);
                    _group.HandleCarRequest(req, _logger.Log,
                                            _requests.HasPendingHallRequestOnFloor,
                                            _requests.ClearHallRequestForFloor);
                }
                else
                {
                    int floor = _random.Next(1, _settings.Floors + 1);
                    Direction dir = floor == _settings.Floors ? Direction.Down :
                                    floor == 1 ? Direction.Up :
                                    (_random.Next(0, 2) == 0 ? Direction.Up : Direction.Down);
                    var req = new Request(floor, dir);
                    _group.HandleHallRequest(req, _logger.Log,
                                             _requests.HasPendingHallRequestOnFloor,
                                             _requests.ClearHallRequestForFloor);
                }
            }

            //var tasks = _group.GetElevators()
            //    .Select(e => Task.Run(() =>
            //        e.ProcessRequests(
            //            _logger.Log,
            //            cts.Token,
            //            _requests.HasPendingRequestOnFloor,
            //            _requests.ClearPendingForFloor)))
            //    .ToList();

            // Optional: cancel after fixed time for demo
            //Task.Delay(TimeSpan.FromSeconds(30)).ContinueWith(_ =>
            //{
            //    _logger.Log("[SYSTEM] Cancelling all elevators...");
            //    cts.Cancel();
            //});

            //try
            //{
            //    Task.WaitAll(tasks.ToArray());
            //}
            //catch (AggregateException ex)
            //{
            //    foreach (var inner in ex.InnerExceptions)
            //        _logger.Log($"[ERROR] {inner.Message}");
            //}

            // Await all elevators before completing
            //await _group.WaitForAllElevatorsAsync();

            Console.ReadKey();

            foreach (var e in _group.GetElevators())
                _logger.Log($"[POSITION] Elevator {e.Id} on floor {e.CurrentFloor}");

            _logger.Log("[SYSTEM] Simulation complete.");
        }
    }
}
