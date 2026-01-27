using ElevatorSystem.Domain;

namespace ElevatorSystem.API.Models
{
    public class RequestDto
    {
        public int Floor { get; set; }
        public Direction? Direction { get; set; }
        public int? ElevatorId { get; set; }
    }

}
