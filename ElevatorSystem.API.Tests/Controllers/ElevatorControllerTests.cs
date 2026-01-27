using ElevatorSystem.API.Controllers;
using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using ElevatorSystem.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace ElevatorSystem.API.Tests.Controllers
{
    public class ElevatorControllerTests
    {
        private readonly Mock<IElevatorGroup> _mockGroup;
        private readonly ElevatorController _controller;
        private readonly ElevatorSettings _settings;

        public ElevatorControllerTests()
        {
            _mockGroup = new Mock<IElevatorGroup>();
            _controller = new ElevatorController(_mockGroup.Object);

            // Default settings for test elevators
            _settings = new ElevatorSettings
            {
                MaxFloor = 10,
                MinFloor = 1,
                PassengerExchangeTimeMs = 500,
                PerFloorTravelTimeMs = 200
            };
        }

        // ---------------------------
        // GetElevators Tests
        // ---------------------------

        [Fact]
        public void GetElevators_ReturnsOk_WithElevatorList()
        {
            // Arrange
            var elevators = new List<Elevator>
            {
                new Elevator(1, _settings),
                new Elevator(2, _settings)
            };

            _mockGroup.Setup(g => g.Elevators).Returns(elevators);

            // Act
            var result = _controller.GetElevators();

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            var returned = okResult.Value as IEnumerable<object>;
            returned.Should().HaveCount(2);
        }

        [Fact]
        public void GetElevators_ReturnsEmptyList_WhenNoElevators()
        {
            // Arrange
            _mockGroup.Setup(g => g.Elevators).Returns(new List<Elevator>());

            // Act
            var result = _controller.GetElevators();

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            var returned = okResult.Value as IEnumerable<object>;
            returned.Should().BeEmpty();
        }

        // ---------------------------
        // GetElevatorStatus Tests
        // ---------------------------

        [Fact]
        public void GetElevatorStatus_ReturnsOk_WhenElevatorExists()
        {
            // Arrange
            var elevator = new Elevator(1, _settings);
            var ReqSubmitFlag = elevator.AddCarRequest(new Request(2, Direction.Down));

            _mockGroup.Setup(g => g.GetElevatorById(1)).Returns(elevator);

            // Act
            var result = _controller.GetElevatorStatus(1);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            dynamic returned = okResult.Value;
            ((int)returned.Id).Should().Be(1);
            ((ElevatorState)returned.State).Should().Be(ElevatorState.Idle); // default state

            var requests = ((IEnumerable<object>)returned.Requests).ToList();
            requests.Should().HaveCount(1);
        }

        [Fact]
        public void GetElevatorStatus_ReturnsNotFound_WhenElevatorDoesNotExist()
        {
            // Arrange
            _mockGroup.Setup(g => g.GetElevatorById(99)).Returns((Elevator)null);

            // Act
            var result = _controller.GetElevatorStatus(99);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public void GetElevatorStatus_ReturnsOk_WithEmptyRequests()
        {
            // Arrange
            var elevator = new Elevator(2, _settings);

            _mockGroup.Setup(g => g.GetElevatorById(2)).Returns(elevator);

            // Act
            var result = _controller.GetElevatorStatus(2);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            dynamic returned = okResult.Value;
            ((int)returned.Id).Should().Be(2);
            ((ElevatorState)returned.State).Should().Be(ElevatorState.Idle);

            var requests = ((IEnumerable<object>)returned.Requests).ToList();
            requests.Should().BeEmpty();
        }
    }
}