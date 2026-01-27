using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using Xunit;

namespace ElevatorSystem.Tests.Sevices
{
    public class RequestServiceTests
    {
        [Fact]
        public void AddHallRequest_ShouldStoreRequest()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var service = new RequestService(Microsoft.Extensions.Options.Options.Create(settings));

            var request = new Request(3, Direction.Up);
            var result = service.AddHallRequest(request);

            Assert.True(result);
            Assert.True(service.HasPendingHallRequestOnFloor(3, 1));
        }

        [Fact]
        public void ClearHallRequest_ShouldRemoveRequest()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var service = new RequestService(Microsoft.Extensions.Options.Options.Create(settings));

            var request = new Request(3, Direction.Up);
            service.AddHallRequest(request);

            service.ClearHallRequestForFloor(3);

            Assert.False(service.HasPendingHallRequestOnFloor(3, 1));
        }

        [Fact]
        public void HasPendingHallRequest_ShouldReturnFalse_WhenNoRequest()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var service = new RequestService(Microsoft.Extensions.Options.Options.Create(settings));

            Assert.False(service.HasPendingHallRequestOnFloor(3, 1));
        }

        [Fact]
        public void GetHallRequest_ShouldReturnRequest_WhenExists()
        {
            var settings = new ElevatorSettings { MaxFloor = 10 };
            var service = new RequestService(Microsoft.Extensions.Options.Options.Create(settings));

            var request = new Request(3, Direction.Up);
            service.AddHallRequest(request);

            var result = service.GetHallRequest(3);

            Assert.NotNull(result);
            Assert.Equal(Direction.Up, result.Direction);
        }

    }
}
