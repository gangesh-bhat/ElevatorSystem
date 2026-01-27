using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Domain
{
    public class ElevatorSettings
    {
        public int MinFloor { get; set; } = 1;
        public int MaxFloor { get; set; } = 10;
        public int NoOfElevators { get; set; } = 1;
        public int PerFloorTravelTimeMs { get; set; } = 10000;
        public int PassengerExchangeTimeMs { get; set; } = 10000;
        public int RequestCount { get; set; } = 10;
        public string SchedulerStrategy { get; set; } = "NearestElevator";
    }

}
