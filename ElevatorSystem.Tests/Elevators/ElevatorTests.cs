using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorSystem.Domain;
using Xunit;

namespace ElevatorSystem.Tests.Elevators
{
    using Xunit;

    public class ElevatorTests
    {
        [Fact]
        public void Elevator_ShouldStartAtGroundFloor()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var elevator = new Elevator(1, settings);

            Assert.Equal(1, elevator.CurrentFloor);
        }

        [Fact]
        public void AddCarRequest_ShouldReject_WhenFloorOutOfRange()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var elevator = new Elevator(1, settings);

            var request = new Request(11, 1);
            var result = elevator.AddCarRequest(request);

            Assert.False(result);
        }

        [Theory]
        [InlineData(2, true)]
        [InlineData(0, false)]
        [InlineData(11, false)]
        public void AddCarRequest_ShouldValidateFloorRange(int floor, bool expected)
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var elevator = new Elevator(1, settings);

            var request = new Request(floor, 1);
            var result = elevator.AddCarRequest(request);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Elevator_ShouldInitializeWithCorrectId()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var elevator = new Elevator(42, settings);

            Assert.Equal(42, elevator.Id);
        }

        [Fact]
        public void Elevator_ShouldRejectDuplicateCarRequest()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var elevator = new Elevator(1, settings);

            var request = new Request(5, 1);
            var first = elevator.AddCarRequest(request);
            var second = elevator.AddCarRequest(request);

            Assert.True(first);
            Assert.False(second);
        }

        [Fact]
        public void Elevator_RemoveCarRequestForFloor_ShouldRemoveMatchingRequest()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var elevator = new Elevator(1, settings);

            elevator.AddCarRequest(new Request(5, 1));
            elevator.RemoveCarRequestForFloor(5);

            Assert.Empty(elevator.CarRequests);
        }
    }
}
