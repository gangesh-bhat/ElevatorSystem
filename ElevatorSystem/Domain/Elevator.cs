using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ElevatorSystem.Domain
{
    public enum ElevatorState { Idle, MovingUp, MovingDown, DoorOpen, DoorClosed }

    public class Elevator
    {
        private readonly List<Request> _carQueue = new();
        private readonly ElevatorSettings _settings;

        public int Id { get; }
        public int CurrentFloor { get; private set; } = 1;
        public ElevatorState State { get; private set; } = ElevatorState.Idle;

        public IReadOnlyCollection<Request> CarRequests
        {
            get
            {
                lock (_carQueue)
                {
                    return _carQueue.ToList().AsReadOnly();
                }
            }
        }

        public Elevator(int id, ElevatorSettings settings)
        {
            Id = id;
            _settings = settings;
        }

        public Elevator(int id, ElevatorSettings settings, int currentFloor)
        {
            Id = id;
            _settings = settings;
            CurrentFloor = currentFloor;
        }

        public bool AddCarRequest(Request request)
        {
            if (request.Floor < 1 || request.Floor > _settings.Floors) return false;
            if (request.ElevatorId != Id) return false;

            lock (_carQueue)
            {
                if (_carQueue.Any(r => r.Floor == request.Floor)) return false; // prevent duplicates
                _carQueue.Add(request);
                return true;
            }
        }

        public void RemoveCarRequestForFloor(int floor)
        {
            lock (_carQueue)
            {
                var remaining = _carQueue.Where(r => r.Floor != floor).ToList();
                _carQueue.Clear();
                foreach (var r in remaining) _carQueue.Add(r);
            }
        }

        public void ProcessRequests(Action<string> log,
                                    CancellationToken token,
                                    Func<int, bool> hasPendingHallRequest,
                                    Func<int, Request?> getHallRequest,
                                    Action<int> clearHallRequest,
                                    Action<int, int> clearAssignedElevatorQueue)
        {
            while (!token.IsCancellationRequested)
            {
                if (_carQueue.Count == 0)
                {
                    State = ElevatorState.Idle;
                    Thread.Sleep(200);
                    continue;
                }

                var next = _carQueue.First();
                if (next != null)
                {
                    _carQueue.Remove(next);

                    // If this is a hall request but already cleared globally, skip it
                    if (next.Direction.HasValue && !hasPendingHallRequest(next.Floor))
                    {
                        continue;
                    }

                    log?.Invoke($"[SERVE] Elevator {Id} starting request to floor {next.Floor}");
                    MoveTo(next.Floor, log, token, hasPendingHallRequest, getHallRequest, clearHallRequest, clearAssignedElevatorQueue);

                    ExchangePassengers(log, token);
                    CloseDoor();

                    // If this was a hall request, clear from global dictionary
                    if (next.Direction.HasValue)
                        clearHallRequest(next.Floor);

                    log?.Invoke($"[COMPLETE] Elevator {Id} finished car request to floor {next.Floor}");
                }
            }
        }

        private void MoveTo(int targetFloor,
                            Action<string> log,
                            CancellationToken token,
                            Func<int, bool> hasPendingHallRequest,
                            Func<int, Request?> getHallRequest,
                            Action<int> clearHallRequest,
                            Action<int, int> clearAssignedElevatorQueue)
        {
            while (CurrentFloor != targetFloor && !token.IsCancellationRequested)
            {
                CurrentFloor += CurrentFloor < targetFloor ? 1 : -1;
                log?.Invoke($"[MOVE] Elevator {Id} at floor {CurrentFloor}");

                // Opportunistic stop only for hall requests
                if (hasPendingHallRequest(CurrentFloor))
                {
                    var hallReq = getHallRequest(CurrentFloor);
                    if (hallReq != null)
                    {

                        log?.Invoke($"[STOP-OPP] Elevator {Id} adhoc stop at floor {CurrentFloor}");

                        if (hallReq.Direction != null && CurrentFloor != targetFloor)
                        {
                            ExchangePassengers(log, token);
                        }

                        clearHallRequest(CurrentFloor);

                        // Also clear from originally assigned elevator’s car queue
                        if (hallReq.ElevatorId.HasValue)
                            clearAssignedElevatorQueue(hallReq.ElevatorId.Value, CurrentFloor);

                    }
                }

                Thread.Sleep(_settings.PerFloorTravelTimeMs);
            }
        }

        private void ExchangePassengers(Action<string> log, CancellationToken token)
        {
            State = ElevatorState.DoorOpen;
            log?.Invoke($"[STOP] Elevator {Id} at floor {CurrentFloor} exchanging passengers...");
            Thread.Sleep(_settings.PassengerExchangeTimeMs);
            log?.Invoke($"[READY] Elevator {Id} exchange complete.");
            State = ElevatorState.DoorClosed;
        }

        private void CloseDoor() => State = ElevatorState.DoorClosed;
    }
}
