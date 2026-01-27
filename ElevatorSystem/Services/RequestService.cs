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
            if (request.Floor < _settings.MinFloor || request.Floor > _settings.MaxFloor)
                return false; // invalid floor

            return _hallRequests.TryAdd(request.Floor, request);
        }
        public Request? GetHallRequest(int floor)
        {
            _hallRequests.TryGetValue(floor, out var req);
            return req;
        }

        public bool HasPendingHallRequestOnFloor(int floor, int direction)
        {
            if (floor < _settings.MinFloor || floor > _settings.MaxFloor) return false;
            //return _hallRequests.ContainsKey(floor);
            return _hallRequests.Where(kv => kv.Key == floor && (int)kv.Value.Direction == direction-1).Any();
        }

        public void ClearHallRequestForFloor(int floor)
        {
            if (floor < _settings.MinFloor || floor > _settings.MaxFloor) return;
            _hallRequests.TryRemove(floor, out _);
        }

        public IEnumerable<Request> GetHallRequests() => _hallRequests.Values;
    }
}
