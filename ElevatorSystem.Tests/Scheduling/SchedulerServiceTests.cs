using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Tests.Scheduling
{
    using ElevatorSystem.Domain;
    using ElevatorSystem.Services;
    using Xunit;

    public class SchedulerServiceTests
    {
        [Fact]
        public void AssignElevator_ShouldUseNearestElevatorStrategy()
        {
            var settings = new ElevatorSettings { Floors = 10 };
            var elevators = new List<Elevator>
                {
                    new Elevator(1, settings, 1),
                    new Elevator(2, settings, 8)
                };

            IScheduler strategy = new NearestElevatorScheduler();
            var schedulerService = new SchedulerService(strategy, elevators);

            var request = new Request(2, Direction.Up);
            var assigned = schedulerService.AssignElevator(request);

            Assert.Equal(1, assigned.Id); // nearest elevator
        }

        [Fact]
        public void AssignElevator_ShouldUseRoundRobinStrategy()
        {
            var settings = new ElevatorSettings { Floors = 10 };
            var elevators = new List<Elevator>
                {
                    new Elevator(1, settings),
                    new Elevator(2, settings)
                };

            IScheduler strategy = new RoundRobinScheduler();
            var schedulerService = new SchedulerService(strategy, elevators);

            var request1 = new Request(2, Direction.Up);
            var request2 = new Request(3, Direction.Up);

            var assigned1 = schedulerService.AssignElevator(request1);
            var assigned2 = schedulerService.AssignElevator(request2);

            Assert.Equal(1, assigned1.Id);
            Assert.Equal(2, assigned2.Id);
        }
    }
}
