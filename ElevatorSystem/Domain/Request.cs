using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Domain
{
    //public enum RequestType { Hall, Car }
    public enum Direction { Up, Down }

    public class Request
    {
        public int Floor { get; }
        public Direction? Direction { get; }
        public int? ElevatorId { get; }

        public Request(int floor, Direction direction)
        {
            Floor = floor;
            Direction = direction;
        }

        public Request(int floor, int elevatorId)
        {
            Floor = floor;
            ElevatorId = elevatorId;
        }
    }

}
