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
    public enum ElevatorState { Idle, MovingUp, MovingDown, DoorOpen }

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
                        log?.Invoke($"[SKIP] Elevator {Id} skipping hall request at floor {next.Floor} (already served)");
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

                        log?.Invoke($"[STOP-OPP] Elevator {Id} opportunistic stop at floor {CurrentFloor}");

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
            State = ElevatorState.Idle;
        }

        private void CloseDoor() => State = ElevatorState.Idle;
    }
    //public class Elevator
    //{
    //    public int Id { get; }
    //    public int CurrentFloor { get; private set; }
    //    public ElevatorState State { get; private set; } = ElevatorState.Idle;

    //    private readonly Door _door = new Door();
    //    private readonly ElevatorSettings _settings;

    //    // Queue stores both hall and car requests assigned to this elevator
    //    private readonly List<Request> _queue = new();

    //    public Elevator(int id, int initialFloor, ElevatorSettings settings)
    //    {
    //        Id = id;
    //        CurrentFloor = initialFloor;
    //        _settings = settings;
    //    }

    //    public void AddRequest(Request request) => _queue.Add(request);

    //    // Direction-aware processing: continue in current direction until no requests remain in that direction
    //    public void ProcessRequests(Action<string> log, CancellationToken token, Func<int, bool> hasPendingRequest, Action<int> clearPendingFloor)
    //    {
    //        while (_queue.Count > 0 && !token.IsCancellationRequested)
    //        {
    //            // Decide direction from the nearest request
    //            var next = GetNextRequestDirectionAware();
    //            if (next is null) break;

    //            var targetFloor = next.Floor;
    //            var direction = targetFloor > CurrentFloor ? Direction.Up : Direction.Down;

    //            // Serve all requests in chosen direction, ordered appropriately
    //            var directionalRequests = _queue
    //                .Where(r => direction == Direction.Up ? r.Floor >= CurrentFloor : r.Floor <= CurrentFloor)
    //                .OrderBy(r => direction == Direction.Up ? r.Floor : -r.Floor) // ascending for Up, descending for Down
    //                .ToList();

    //            foreach (var request in directionalRequests)
    //            {
    //                if (token.IsCancellationRequested) return;

    //                // Remove from queue when starting to serve
    //                _queue.Remove(request);

    //                log?.Invoke($"[SERVE] Elevator {Id} serving {request.Type} to floor {request.Floor} ({direction})");
    //                MoveTo(request.Floor, log, token, hasPendingRequest, clearPendingFloor);
    //                ExchangePassengers(log, token);
    //                CloseDoor();
    //                clearPendingFloor.Invoke(CurrentFloor);
    //            }

    //            // Loop continues: if opposite-direction requests remain, the next iteration will pick them
    //        }

    //        if (token.IsCancellationRequested)
    //            log?.Invoke($"[CANCEL] Elevator {Id} stopping gracefully at floor {CurrentFloor}");
    //    }

    //    private Request? GetNextRequestDirectionAware()
    //    {
    //        if (_queue.Count == 0) return null;
    //        // Choose the closest request to set direction seed
    //        return _queue.OrderBy(r => Math.Abs(r.Floor - CurrentFloor)).FirstOrDefault();
    //    }

    //    public void MoveTo(int targetFloor, Action<string> log, CancellationToken token, Func<int, bool> hasPendingRequest, Action<int> clearPendingFloor)
    //    {
    //        if (targetFloor == CurrentFloor)
    //        {
    //            State = ElevatorState.DoorOpen;
    //            _door.Open();
    //            return;
    //        }

    //        State = targetFloor > CurrentFloor ? ElevatorState.MovingUp : ElevatorState.MovingDown;

    //        while (CurrentFloor != targetFloor)
    //        {
    //            if (token.IsCancellationRequested) return;

    //            int step = State == ElevatorState.MovingUp ? 1 : -1;
    //            int nextFloor = CurrentFloor + step;

    //            // Opportunistic stop: serve pending request at nextFloor if any
    //            if (hasPendingRequest(nextFloor) && nextFloor != targetFloor)
    //            {
    //                CurrentFloor = nextFloor;
    //                log?.Invoke($"[STOP-OPP] Elevator {Id} opportunistic stop at floor {CurrentFloor}");
    //                ExchangePassengers(log, token);
    //                CloseDoor();

    //                // Clear pending flag for this floor
    //                clearPendingFloor?.Invoke(CurrentFloor);

    //                State = targetFloor > CurrentFloor ? ElevatorState.MovingUp : ElevatorState.MovingDown;

    //                continue; // continue toward target
    //            }

    //            Thread.Sleep(_settings.PerFloorTravelTimeMs);
    //            CurrentFloor = nextFloor;
    //            log?.Invoke($"[MOVE] Elevator {Id} at floor {CurrentFloor}");
    //        }

    //        State = ElevatorState.DoorOpen;
    //        _door.Open();
    //    }

    //    public void ExchangePassengers(Action<string> log, CancellationToken token)
    //    {
    //        if (token.IsCancellationRequested) return;
    //        log?.Invoke($"[STOP] Elevator {Id} at floor {CurrentFloor} exchanging passengers...");
    //        Thread.Sleep(_settings.PassengerExchangeTimeMs);
    //        log?.Invoke($"[READY] Elevator {Id} exchange complete.");
    //    }

    //    public void CloseDoor()
    //    {
    //        _door.Close();
    //        State = ElevatorState.Idle;
    //    }
    //}
}
