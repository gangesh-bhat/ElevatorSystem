using ElevatorSystem.Domain;
using ElevatorSystem.Services.Interfaces;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Services
{
    public class RequestService : IRequestService
    {
        private readonly ConcurrentDictionary<int, Request> _hallRequests = new();
        private readonly ElevatorSettings _settings;

        public RequestService(IOptions<ElevatorSettings> options)
        {
            _settings = options.Value;
        }

        public bool AddHallRequest(Request request)
        {
            if (request.Floor < 1 || request.Floor > _settings.Floors)
                return false; // invalid floor

            return _hallRequests.TryAdd(request.Floor, request);
        }
        public Request? GetHallRequest(int floor)
        {
            _hallRequests.TryGetValue(floor, out var req);
            return req;
        }

        public bool HasPendingHallRequestOnFloor(int floor)
        {
            if (floor < 1 || floor > _settings.Floors) return false;
            return _hallRequests.ContainsKey(floor);
        }

        public void ClearHallRequestForFloor(int floor)
        {
            if (floor < 1 || floor > _settings.Floors) return;
            _hallRequests.TryRemove(floor, out _);
        }

        public IEnumerable<Request> GetHallRequests() => _hallRequests.Values;
    }



    //public class RequestService : IRequestService
    //{
    //    private readonly ConcurrentQueue<Request> _hallRequests = new();
    //    private readonly ConcurrentDictionary<int, ConcurrentQueue<Request>> _carRequestsByElevator = new();
    //    private readonly ConcurrentDictionary<int, byte> _pendingFloors = new(); // acts as a set of floors with any pending request
    //    private readonly ElevatorSettings _settings;

    //    public RequestService(IOptions<ElevatorSettings> settings)
    //    {
    //        _settings = settings.Value;
    //    }

    //    public void AddHallRequest(Request request)
    //    {
    //        if (request.Floor < 1 || request.Floor > _settings.Floors) return;
    //        _hallRequests.Enqueue(request);
    //        _pendingFloors[request.Floor] = 1;
    //    }

    //    public void AddCarRequest(Request request)
    //    {
    //        if (!request.ElevatorId.HasValue) return;
    //        if (request.Floor < 1 || request.Floor > _settings.Floors) return;

    //        var q = _carRequestsByElevator.GetOrAdd(request.ElevatorId.Value, _ => new ConcurrentQueue<Request>());
    //        q.Enqueue(request);
    //        _pendingFloors[request.Floor] = 1;
    //    }

    //    public Request? GetNextHallRequest()
    //    {
    //        if (_hallRequests.TryDequeue(out var req))
    //        {
    //            ClearPendingForFloor(req.Floor);
    //            return req;
    //        }
    //        return null;
    //    }

    //    public IEnumerable<Request> DrainCarRequestsForElevator(int elevatorId)
    //    {
    //        if (_carRequestsByElevator.TryGetValue(elevatorId, out var q))
    //        {
    //            var drained = new List<Request>();
    //            while (q.TryDequeue(out var req))
    //            {
    //                drained.Add(req);
    //                ClearPendingForFloor(req.Floor);
    //            }
    //            return drained;
    //        }
    //        return Enumerable.Empty<Request>();
    //    }

    //    public bool HasPendingRequestOnFloor(int floor)
    //    {
    //        if (floor < 1 || floor > _settings.Floors) return false;
    //        return _pendingFloors.ContainsKey(floor);
    //    }

    //    /// <summary>
    //    /// Remove the floor from pending if no hall or car requests remain for it.
    //    /// </summary>
    //    public void ClearPendingForFloor(int floor)
    //    {
    //        if (floor < 1 || floor > _settings.Floors) return;

    //        bool hallStillPending = _hallRequests.Any(r => r.Floor == floor);
    //        bool carStillPending = _carRequestsByElevator.Values.Any(q => q.Any(r => r.Floor == floor));

    //        if (!hallStillPending && !carStillPending)
    //        {
    //            _pendingFloors.TryRemove(floor, out _);
    //        }
    //    }

    //}
}
