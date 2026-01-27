using ElevatorSystem.Domain;

namespace ElevatorSystem.Services.Interfaces
{
    public interface IElevatorGroup
    {
        IReadOnlyList<Elevator> Elevators { get; }

        void ClearAssignedElevatorQueue(int elevatorId, int floor);
        Elevator GetElevatorById(int id);
        IEnumerable<Elevator> GetElevators();
        bool HandleCarRequest(Request request, Func<string, Task> log, Func<int, int, bool> hasPendingHallRequest, Action<int> clearHallRequest);
        bool HandleHallRequest(Request request, Func<string, Task> log, Func<int, int, bool> hasPendingHallRequest, Action<int> clearHallRequest);
        bool SubmitCarRequest(Request request);
        bool SubmitHallRequest(Request request);
    }
}