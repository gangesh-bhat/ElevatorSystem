using ElevatorSystem.API.Utilities;
using ElevatorSystem.Domain;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace ElevatorSystem.API.Models
{
    public class CarRequestDto
    {
        [IsValidFloorRange(ErrorMessage = "Valid floor number is required.")]
        public int Floor { get; set; }

        [IsNumeric(ErrorMessage = "ElevatorId is required.")]
        public int ElevatorId { get; set; }
    }
}
