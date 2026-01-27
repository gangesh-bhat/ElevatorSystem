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
        public void HybridScheduler_ShouldAssignIdleElevator_WhenAvailable()
        {
            var settings = new ElevatorSettings { MaxFloor = 10, PerFloorTravelTimeMs = 1000, PassengerExchangeTimeMs = 500 };
            var elevators = new List<Elevator>
            {
                new Elevator(1, settings, 5) { }, // idle at floor 5
                new Elevator(2, settings, 8) { }  // idle at floor 8
            };

            IScheduler strategy = new HybridScheduler(settings);
            var schedulerService = new SchedulerService(strategy, elevators);

            var request = new Request(6, Direction.Up);
            var assigned = schedulerService.AssignElevator(request);

            Assert.Equal(1, assigned.Id); // closer idle elevator at floor 5
        }

        [Fact]
        public void HybridScheduler_ShouldAssignElevator_MovingInSameDirection()
        {
            var settings = new ElevatorSettings { MaxFloor = 10, PerFloorTravelTimeMs = 1000, PassengerExchangeTimeMs = 500 };
            var elevators = new List<Elevator>
            {
                new Elevator(1, settings, 2), // moving down
                new Elevator(2, settings, 3)  // moving up
            };
            elevators[1].AddCarRequest(new Request(5, Direction.Up));
            elevators[1].ForceState(ElevatorState.MovingUp);

            IScheduler strategy = new HybridScheduler(settings);
            var schedulerService = new SchedulerService(strategy, elevators);

            var request = new Request(6, Direction.Up);
            var assigned = schedulerService.AssignElevator(request);

            Assert.Equal(2, assigned.Id); // elevator moving up is chosen
        }

        [Fact]
        public void HybridScheduler_ShouldConsiderIntermediateStops_InETA()
        {
            var settings = new ElevatorSettings { MaxFloor = 10, PerFloorTravelTimeMs = 1000, PassengerExchangeTimeMs = 500 };
            var elevators = new List<Elevator>
            {
                new Elevator(1, settings, 1),
                new Elevator(2, settings, 1)
            };

            // Elevator 1 has intermediate stop between current floor and target
            elevators[0].ForceState(ElevatorState.MovingUp);
            elevators[0].AddCarRequest(new Request(3, Direction.Up));

            // Elevator 2 has no intermediate stops
            elevators[1].ForceState(ElevatorState.MovingUp);

            IScheduler strategy = new HybridScheduler(settings);
            var schedulerService = new SchedulerService(strategy, elevators);

            var request = new Request(5, Direction.Up);
            var assigned = schedulerService.AssignElevator(request);

            Assert.Equal(2, assigned.Id); // Elevator 2 wins because Elevator 1 has extra stop
        }

        [Fact]
        public void HybridScheduler_ShouldFallback_WhenNoIdleOrSameDirectionElevator()
        {
            var settings = new ElevatorSettings { MaxFloor = 10, PerFloorTravelTimeMs = 1000, PassengerExchangeTimeMs = 500 };
            var elevators = new List<Elevator>
            {
                new Elevator(1, settings, 1),
                new Elevator(2, settings, 9)
            };

            elevators[0].ForceState(ElevatorState.MovingDown);
            elevators[1].ForceState(ElevatorState.MovingDown);

            IScheduler strategy = new HybridScheduler(settings);
            var schedulerService = new SchedulerService(strategy, elevators);

            var request = new Request(5, Direction.Up);
            var assigned = schedulerService.AssignElevator(request);

            Assert.NotNull(assigned); // should still assign closest elevator instead of throwing
            Assert.Equal(1, assigned.Id); // elevator 1 is closer to floor 5 than elevator 2
        }

        [Fact]
        public void HybridScheduler_ShouldThrow_WhenNoElevatorsAvailable()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var elevators = new List<Elevator>(); // empty list

            IScheduler strategy = new HybridScheduler(settings);
            var schedulerService = new SchedulerService(strategy, elevators);

            var request = new Request(5, Direction.Up);

            Assert.Throws<InvalidOperationException>(() => schedulerService.AssignElevator(request));
        }

        [Fact]
        public void AssignElevator_ShouldUseRoundRobinStrategy()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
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
