using Asp.Versioning;
using ElevatorSystem.API.Models;
using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using ElevatorSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ElevatorSystem.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class ElevatorController : ControllerBase
    {
        private readonly IElevatorGroup _group;
        public ElevatorController(IElevatorGroup group)
        {
            _group = group;
        }

        [MapToApiVersion("1.0")]
        [HttpGet]
        public IActionResult GetElevators()
        {
            var elevators = _group.Elevators.Select(elevator => new
            {
                elevator.Id,
                elevator.CurrentFloor,
                elevator.State,
                Requests = elevator.CarRequests.Select(r => new { r.Floor, r.Direction })
            });

            return Ok(elevators);
        }

        [MapToApiVersion("1.0")]
        [HttpGet("{id:int:min(1)}")]
        public IActionResult GetElevatorStatus(int id)
        {
            var elevator = _group.GetElevatorById(id);
            if (elevator == null) return NotFound();

            return Ok(new ElevatorDto
            {
                Id = elevator.Id,
                CurrentFloor = elevator.CurrentFloor,
                State = elevator.State,
                Requests = elevator.CarRequests.Select(r => new RequestDto { ElevatorId = r.ElevatorId, Floor = r.Floor, Direction = r.Direction })
            });
        }
    }
}
