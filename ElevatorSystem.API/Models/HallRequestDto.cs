using ElevatorSystem.API.Utilities;
using ElevatorSystem.Domain;
using System.ComponentModel.DataAnnotations;

namespace ElevatorSystem.API.Models
{
    public class HallRequestDto
    {
        [IsValidFloorRange(ErrorMessage = "Valid floor number is required.")]
        public int Floor { get; set; }

        [Required(ErrorMessage = "Direction is required.")]
        public Direction Direction { get; set; }
    }
}
