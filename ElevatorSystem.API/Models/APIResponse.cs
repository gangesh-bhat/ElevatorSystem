namespace ElevatorSystem.API.Models
{
    public class APIResponse
    {
        public string RequestId { get; set; }

        public string RequestType { get; set; }

        public bool Success { get; set; }

        public int AssignedElevator { get; set; }

        public string Message { get; set; }
    }
}
