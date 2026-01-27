using Asp.Versioning;
using ElevatorSystem.API.Models;
using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using ElevatorSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ElevatorSystem.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        private readonly IElevatorGroup _group;

        public RequestController(IElevatorGroup group)
        {
            _group = group;
        }

        [HttpPost("Car")]
        [MapToApiVersion("1.0")]
        public IActionResult CarRequest([FromBody]CarRequestDto request)
        { 
            if (_group.SubmitCarRequest(new Request(request.Floor, request.ElevatorId)))
            {
                return Ok(new APIResponse {
                    RequestId = Guid.NewGuid().ToString(),
                    RequestType = "Car",
                    AssignedElevator = request.ElevatorId,
                    Success = true,
                    Message = $"Car request for floor {request.Floor} to elevator {request.ElevatorId} submitted successfully"
                });
            }
            return BadRequest();
        }

        [HttpPost("Hall")]
        [MapToApiVersion("1.0")]
        public IActionResult HallRequest([FromBody] HallRequestDto request)
        {
            if (_group.SubmitHallRequest(new Request(request.Floor, request.Direction)))
            {
                return Ok(new APIResponse {
                    RequestId = Guid.NewGuid().ToString(),
                    RequestType = "Hall",
                    Success = true,
                    Message = $"Hall request from floor {request.Floor} for {request.Direction} direction is submitted successfully"
                });
            }
            return BadRequest();
        }
    }
}
