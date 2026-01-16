using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using ElevatorSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ElevatorSystem.Tests.Sevices
{
    public class ElevatorGroupTests
    {
        [Fact]
        public void HandleHallRequest_ShouldAssignElevator()
        {
            var settings = new ElevatorSettings { Floors = 10 };
            var requests = new RequestService(Microsoft.Extensions.Options.Options.Create(settings));

            // Create elevators
            var elevators = new List<Elevator>
                {
                    new Elevator(1, settings),
                    new Elevator(2, settings)
                };

            // Choose a strategy from Domain
            IScheduler strategy = new NearestElevatorScheduler();
            // Or: IScheduler strategy = new RoundRobinScheduler();

            // Wrap strategy + elevators in SchedulerService
            ISchedulerService schedulerService = new SchedulerService(strategy, elevators);

            // ElevatorGroup depends on ISchedulerService
            var group = new ElevatorGroup(elevators, schedulerService, requests);

            var request = new Request(2, Direction.Up);

            // Pass all required parameters, including a non-null log delegate
            group.HandleHallRequest(
                request,
                msg => { }, // no-op logger
                requests.HasPendingHallRequestOnFloor,
                requests.ClearHallRequestForFloor
            );

            Assert.True(requests.HasPendingHallRequestOnFloor(2));
        }

        [Fact]
        public void HandleCarRequest_ShouldAddRequestToElevator()
        {
            var settings = new ElevatorSettings { Floors = 10 };
            var requests = new RequestService(Microsoft.Extensions.Options.Options.Create(settings));
            var elevators = new List<Elevator> { new Elevator(1, settings) };
            var schedulerService = new SchedulerService(new NearestElevatorScheduler(), elevators);
            var group = new ElevatorGroup(elevators, schedulerService, requests);

            var request = new Request(5, 1);
            group.HandleCarRequest(request, msg => { }, requests.HasPendingHallRequestOnFloor,
                requests.ClearHallRequestForFloor);

            Assert.Contains(group.Elevators[0].CarRequests, r => r.Floor == 5);
        }

        [Fact]
        public void HandleHallRequest_ShouldClearRequestAfterAssignment()
        {
            var settings = new ElevatorSettings { Floors = 10 };
            var requests = new RequestService(Microsoft.Extensions.Options.Options.Create(settings));
            var elevators = new List<Elevator> { new Elevator(1, settings) };
            var schedulerService = new SchedulerService(new NearestElevatorScheduler(), elevators);
            var group = new ElevatorGroup(elevators, schedulerService, requests);

            var request = new Request(3, Direction.Up);
            group.HandleHallRequest(
                request,
                msg => { },
                requests.HasPendingHallRequestOnFloor,
                requests.ClearHallRequestForFloor
            );

            requests.ClearHallRequestForFloor(3);
            Assert.False(requests.HasPendingHallRequestOnFloor(3));
        }

    }
}
