using ElevatorSystem.Domain;

namespace ElevatorSystem.API.Models
{
   public class ElevatorDto
    {
        public int Id { get; set; }
        public int CurrentFloor { get; set; }
        public ElevatorState State { get; set; }
        public IEnumerable<RequestDto> Requests { get; set; }
    }

}
