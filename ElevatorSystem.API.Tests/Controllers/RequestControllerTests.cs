using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using ElevatorSystem.API.Controllers;
using ElevatorSystem.API.Models;
using ElevatorSystem.Domain;
using ElevatorSystem.Services.Interfaces;
using System;

namespace ElevatorSystem.API.Tests.Controllers
{
    public class RequestControllerTests
    {
        private readonly Mock<IElevatorGroup> _mockGroup;
        private readonly RequestController _controller;

        public RequestControllerTests()
        {
            _mockGroup = new Mock<IElevatorGroup>();
            _controller = new RequestController(_mockGroup.Object);
        }

        // ---------------------------
        // CarRequest Tests
        // ---------------------------

        [Fact]
        public void CarRequest_ReturnsOk_WhenSubmissionSucceeds()
        {
            // Arrange
            var dto = new CarRequestDto { Floor = 5, ElevatorId = 1 };
            _mockGroup.Setup(g => g.SubmitCarRequest(It.IsAny<Request>())).Returns(true);

            // Act
            var result = _controller.CarRequest(dto);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            var response = okResult.Value as APIResponse;
            response.Should().NotBeNull();
            response.Success.Should().BeTrue();
            response.RequestType.Should().Be("Car");
            response.AssignedElevator.Should().Be(1);
        }

        [Fact]
        public void CarRequest_ReturnsBadRequest_WhenSubmissionFails()
        {
            // Arrange
            var dto = new CarRequestDto { Floor = 5, ElevatorId = 1 };
            _mockGroup.Setup(g => g.SubmitCarRequest(It.IsAny<Request>())).Returns(false);

            // Act
            var result = _controller.CarRequest(dto);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
        }

        [Fact]
        public void CarRequest_ModelValidationFails_WhenElevatorIdMissing()
        {
            // Arrange
            var dto = new CarRequestDto { Floor = 5, ElevatorId = 0 }; // invalid per [IsNumeric]

            _controller.ModelState.AddModelError("ElevatorId", "ElevatorId is required");

            // Act
            var result = _controller.CarRequest(dto);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
        }

        [Fact]
        public void CarRequest_ModelValidationFails_WhenFloorOutOfRange()
        {
            // Arrange
            var dto = new CarRequestDto { Floor = -1, ElevatorId = 1 }; // invalid per [IsValidFloorRange]

            _controller.ModelState.AddModelError("Floor", "Valid floor number is required");

            // Act
            var result = _controller.CarRequest(dto);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
        }

        // ---------------------------
        // HallRequest Tests
        // ---------------------------

        [Fact]
        public void HallRequest_ReturnsOk_WhenSubmissionSucceeds()
        {
            // Arrange
            var dto = new HallRequestDto { Floor = 3, Direction = Direction.Up };
            _mockGroup.Setup(g => g.SubmitHallRequest(It.IsAny<Request>())).Returns(true);

            // Act
            var result = _controller.HallRequest(dto);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            var response = okResult.Value as APIResponse;
            response.Should().NotBeNull();
            response.Success.Should().BeTrue();
            response.RequestType.Should().Be("Hall");
            response.Message.Should().Contain("Hall request from floor 3");
        }

        [Fact]
        public void HallRequest_ReturnsBadRequest_WhenSubmissionFails()
        {
            // Arrange
            var dto = new HallRequestDto { Floor = 3, Direction = Direction.Up };
            _mockGroup.Setup(g => g.SubmitHallRequest(It.IsAny<Request>())).Returns(false);

            // Act
            var result = _controller.HallRequest(dto);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
        }

        [Fact]
        public void HallRequest_ModelValidationFails_WhenDirectionMissing()
        {
            // Arrange
            var dto = new HallRequestDto { Floor = 3, Direction = 0 }; // invalid per [Required]

            _controller.ModelState.AddModelError("Direction", "Direction is required");

            // Act
            var result = _controller.HallRequest(dto);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
        }

        [Fact]
        public void HallRequest_ModelValidationFails_WhenFloorOutOfRange()
        {
            // Arrange
            var dto = new HallRequestDto { Floor = -1, Direction = Direction.Up };

            _controller.ModelState.AddModelError("Floor", "Valid floor number is required");

            // Act
            var result = _controller.HallRequest(dto);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
        }
    }
}