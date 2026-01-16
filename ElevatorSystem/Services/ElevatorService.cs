//using ElevatorSystem.Domain;
//using ElevatorSystem.Services.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ElevatorSystem.Services
//{
//    public class ElevatorService : IElevatorService
//    {
//        private readonly ILoggingService _logger;
//        public Elevator Elevator { get; }

//        public ElevatorService(Elevator elevator, ILoggingService logger)
//        {
//            Elevator = elevator;
//            _logger = logger;
//        }

//        public void HandleRequest(Request request, CancellationToken token, Func<int, bool> hasPendingRequest, Action<int> clearPendingFloor)
//        {
//            var typeLabel = request.Type == RequestType.Hall ? "Hall" : "Car";
//            _logger.Log($"Request for floor [{typeLabel}] assigned to Elevator {Elevator.Id} -> floor {request.Floor}");

//            Elevator.MoveTo(request.Floor, _logger.Log, token, hasPendingRequest, clearPendingFloor);
//            Elevator.ExchangePassengers(_logger.Log, token);
//            Elevator.CloseDoor();
//            _logger.Log($"Elevator {Elevator.Id} ready to move again from floor {Elevator.CurrentFloor}");

//            //For Iot integration events like ElevatorArrived, Door Movement, Time can be publish via kafka
//        }
//    }
//}
