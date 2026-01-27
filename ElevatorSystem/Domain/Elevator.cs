using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ElevatorSystem.Domain
{
    public enum ElevatorState { Idle, MovingUp, MovingDown }

    public class Elevator
    {
        private readonly List<Request> _carQueue = new();
        private readonly ElevatorSettings _settings;

        public int Id { get; }
        public int CurrentFloor { get; private set; } = 1;
        public ElevatorState State { get; private set; } = ElevatorState.Idle;

        public event EventHandler<ElevatorMovedEventArgs>? ElevatorMoved;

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
            if (request.Floor < _settings.MinFloor || request.Floor > _settings.MaxFloor) return false;
            if (request.ElevatorId.HasValue && request.ElevatorId != Id) return false;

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

        public async Task ProcessRequests(
            Func<string, Task> log,
            CancellationToken token,
            Func<int,int, bool> hasPendingHallRequest,
            Func<int, Request?> getHallRequest,
            Action<int> clearHallRequest,
            Action<int, int> clearAssignedElevatorQueue)
        {
            while (!token.IsCancellationRequested)
            {
                // If no requests, go idle
                if (!_carQueue.Any())
                {
                    if (State != ElevatorState.Idle)
                    {
                        State = ElevatorState.Idle;
                        ElevatorMoved?.Invoke(this, new ElevatorMovedEventArgs(Id, CurrentFloor, State.ToString()));
                    }
                    await Task.Delay(500, token);
                    continue;
                }

                // Decide which direction to go if idle based on the first request comming
                if (State == ElevatorState.Idle)
                {
                    if (_carQueue.Any())
                    {
                        var carReq = _carQueue.First();

                        if (carReq.Floor == CurrentFloor)
                        {
                            ExchangePassengers(log, token);
                            ServeRequestsAtFloor(CurrentFloor, clearHallRequest, clearAssignedElevatorQueue);
                        }
                        else
                        {
                            State = carReq.Floor > CurrentFloor ? ElevatorState.MovingUp : ElevatorState.MovingDown;
                            ElevatorMoved?.Invoke(this, new ElevatorMovedEventArgs(Id, CurrentFloor, State.ToString()));
                        }
                    }
                }

                // Serve requests in current direction & then look for other direction
                if (State == ElevatorState.MovingUp)
                {
                    var nextFloor = CurrentFloor + 1;
                    if (nextFloor <= _settings.MaxFloor)
                    {
                        await MoveTo(nextFloor, log, token);
                        // Opportunistic stops
                        if (HasRequestAtFloor(CurrentFloor, (int)State, hasPendingHallRequest))
                        {
                            ExchangePassengers(log, token);
                            ServeRequestsAtFloor(nextFloor, clearHallRequest, clearAssignedElevatorQueue);
                        }
                    }
                    else
                    {
                        State = ElevatorState.MovingDown;
                    }
                }
                else if (State == ElevatorState.MovingDown)
                {
                    var nextFloor = CurrentFloor - 1;
                    if (nextFloor >= 1)
                    {
                        await MoveTo(nextFloor, log, token);

                        // Opportunistic stops
                        if (HasRequestAtFloor(CurrentFloor, (int)State, hasPendingHallRequest))
                        {
                            ServeRequestsAtFloor(nextFloor, clearHallRequest, clearAssignedElevatorQueue);
                            ExchangePassengers(log, token);
                        }
                    }
                    else
                    {
                        State = ElevatorState.MovingUp;
                    }
                }
            }
        }

        private async Task MoveTo(int floor, Func<string, Task> log, CancellationToken token)
        {
            await Task.Delay(_settings.PerFloorTravelTimeMs, token); // simulating per floor travel time
            
            CurrentFloor = floor;
            ElevatorMoved?.Invoke(this, new ElevatorMovedEventArgs(Id, floor, State.ToString()));

            await log($"Elevator {Id} arrived at floor {floor}");
        }

        private bool HasRequestAtFloor(int floor, int direction, Func<int,int, bool> hasPendingHallRequest)
        {
            return _carQueue.Any(r => r.Floor == floor) || hasPendingHallRequest(floor, direction);
        }

        private void ServeRequestsAtFloor(int floor, Action<int> clearHallRequest, Action<int, int> clearAssignedElevatorQueue)
        {
            // Clear hall requests
            clearHallRequest(floor);

            // Clear car requests
            var carRequests = _carQueue.Where(r => r.Floor == floor).ToList();
            foreach (var req in carRequests)
            {
                _carQueue.Remove(req);
                clearAssignedElevatorQueue(Id, floor);
            }
        }

        private void ExchangePassengers(Func<string, Task> log, CancellationToken token)
        {
            ElevatorMoved?.Invoke(this, new ElevatorMovedEventArgs(Id, CurrentFloor, State.ToString()));
            ElevatorMoved?.Invoke(this, new ElevatorMovedEventArgs(Id, CurrentFloor, "RequestedStop"));
            log($"[STOP] Elevator {Id} at floor {CurrentFloor} exchanging passengers...");
            Thread.Sleep(_settings.PassengerExchangeTimeMs);
            log($"[READY] Elevator {Id} exchange complete.");
        }

        public record ElevatorMovedEventArgs(int ElevatorId, int Floor, string Direction);

        public void ForceState(ElevatorState state)
        {
            State = state;
        }
    }
}
